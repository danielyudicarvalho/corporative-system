namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;
    public partial class DividaAtiva
    {
        public bool PodeGerarNotificacaoInscricao()
        {
            return FaseValorID == EFaseDividaAtiva.Administrativa
                && ProcessoAdministrativo != null
                && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && SituacaoPagamentoPermiteGerarNovaCobranca()
                && new[] { ESituacaoDividaAtiva.GERADO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA,ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA }.Contains(SituacaoValorID)
                && !PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA)
                && (!PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                || ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)?.NotificacaoInscricao?.ProcessoAdmPostagem == null
                || !new[]
                {
                    ESituacaoPostagem.ENVIADO_AOS_CORREIOS,
                    ESituacaoPostagem.RECEBIDO_AR,
                    ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL,
                    ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
                }.Contains(ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição).NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID));
        }

        public bool PodeCancelarNotificacaoInscricao()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA
                && ProcessoAdministrativo != null
                && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Notificação_de_Inscrição
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && (DividaAtivaCobrancaValida.ControlePagamentoValido?.Pagamento?.Titulo == null
                || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento()
                || DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                && (DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem == null
                || new[] { ESituacaoPostagem.NÃO_POSTADO, ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO }.Contains(DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID));
        }

        public bool PodePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaNotificacaoInscricao()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.MemoriasDeCalculos.Any()
                && !DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmDocumentoID.HasValue;
        }

        internal void VerificaSePodeCancelarNotificacaoInscricao()
        {
            if (DividaAtivaCobrancaValida.SituacaoPagamentoValorID.HasValue)
            {
                DividaAtivaCobrancaValida.VerificaSeEstaComSituacaoDePagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO);
                if (!DividaAtivaCobrancaValida.EhValido) AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
            }

            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            VerificaSePodeCancelarNotificacaoInscricaoPorPostagem();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void CancelarNotificacaoInscricao(int usuarioID)
        {
            VerificaSePodeCancelarNotificacaoInscricao();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.Cancelar(usuarioID);
            if (DividaAtivaCobrancaValida.EhValido)
            {
                AtualizarSituacao(ESituacaoDividaAtiva.GERADO, usuarioID);
                AdicionarHistorico(EAcaoDividaAtiva.Notificação_de_Inscrição_Cancelada, usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
        }

        internal void GerarNotificacaoInscricao(DividaAtivaCobranca cobranca, int usuarioID)
        {
            VerificaSePodeGerarNotificacaoInscricao();
            
            if (!EhValido) return;

            cobranca.VerificaSeCobrancaEhDoTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição);
            if (!cobranca.EstadoValidoCobranca(DataRecebimento))
            {
                AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return;
            }

            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição))
            {
                CancelarNotificacaoInscricao(usuarioID);
                if (!EhValido) return;
            }

            AdicionarCobrancaAtribuindoUltimaCobrancaValida(cobranca);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;
            AdicionarHistorico(EAcaoDividaAtiva.Notificação_de_Inscrição_Gerada, usuarioID);
            if (!EhValido) return;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarProcessoAdmDocumentoECriarVinculoDePostagemNaNotificacaoInscricao(int processoAdmDocumentoID, int usuarioID)
        {
            VerificaSePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaNotificacaoInscricao();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.NotificacaoInscricao.InformarProcessoAdmDocumentoID(processoAdmDocumentoID);
            DividaAtivaCobrancaValida.NotificacaoInscricao.CriarVinculoDePostagem(ProcessoAdministrativo, ObterInteressado().Pessoa, usuarioID);

            if (DividaAtivaCobrancaValida.NotificacaoInscricao.EhValido)
            {
                AtribuirUsuarioEDataDeAtualizacao(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.NotificacaoInscricao.ObterMensagens());
        }

        internal void InformarDataPrevisaoInscricaoEmDivida(int usuarioID)
        {
            VerificaSePodeInformarDataPrevisaoInscricaoEmDivida();
            
            if(!EhValido) return;

            DividaAtivaCobrancaValida.NotificacaoInscricao.InformarDataPrevisaoInscricaoDivida();

            if (!EhValido) return;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void VerificaSePodeGerarNotificacaoInscricao()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            VerificaSeEstaComSituacao(new[] { ESituacaoDividaAtiva.GERADO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA,ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA });
            if (!EhValido) return;

            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA))
            {
                AdicionarQuebraDeRegra("O processo possui CDA gerada!");
                return;
                
            }
            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição))
            {
                var cobrancaNotificacao = ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição);
                var situacoesPostagensNaoPermitidas = new[]
                {
                    ESituacaoPostagem.ENVIADO_AOS_CORREIOS,
                    ESituacaoPostagem.RECEBIDO_AR,
                    ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL,
                    ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
                };

                if (cobrancaNotificacao.NotificacaoInscricao.ProcessoAdmPostagem != null && situacoesPostagensNaoPermitidas.Contains(cobrancaNotificacao.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID))
                    AdicionarQuebraDeRegra($"Não é permitido gerar notificação de inscrição com a situação de postagem igual a {string.Join(" ou ", situacoesPostagensNaoPermitidas.Select(x => x.Descricao()))}!");
            }

            VerificaSeEstaNaFase(EFaseDividaAtiva.Administrativa);
            VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca();
            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            

        }

        internal void VerificaSePodeInformarDataPrevisaoInscricaoEmDivida()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA);
            if (!EhValido) return;

            DividaAtivaCobrancaValida.NotificacaoInscricao.VerificaSeASituacaoDaPostagemEhPublicadoEmDiarioOuArRecebido();

            if(!DividaAtivaCobrancaValida.NotificacaoInscricao.EhValido)
                AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.NotificacaoInscricao.ObterMensagens());
        }


        private void VerificaSePodeCancelarNotificacaoInscricaoPorPostagem()
        {
            if (DividaAtivaCobrancaValida?.NotificacaoInscricao?.ProcessoAdmPostagem == null
                || new[] { ESituacaoPostagem.NÃO_POSTADO, ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO }.Contains(DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID)) return;

            AdicionarQuebraDeRegra("A notificação de inscrição já foi postada!");
        }
        private void VerificaSePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaNotificacaoInscricao()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA);
            if (!EhValido) return;

            DividaAtivaCobrancaValida.VerificaSePossuiMemoriaDeCalculo();
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
                return;
            }

            DividaAtivaCobrancaValida.NotificacaoInscricao.VerificaSePodeInformarProcessoAdmDocumento();
            if (DividaAtivaCobrancaValida.NotificacaoInscricao.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.NotificacaoInscricao.ObterMensagens());
        }
    }
}