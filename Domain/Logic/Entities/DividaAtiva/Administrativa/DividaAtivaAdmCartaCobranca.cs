namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;
    public partial class DividaAtiva
    {
        public bool PodeGerarCartaCobranca()
        {
            return FaseValorID == EFaseDividaAtiva.Administrativa
                && ProcessoAdministrativo != null
                && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && new[] { ESituacaoDividaAtiva.GERADO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA }.Contains(SituacaoValorID)
                && !PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA)
                && !PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                && (ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)?.CartaCobranca?.ProcessoAdmPostagem == null
                || !new[]
                {
                    ESituacaoPostagem.ENVIADO_AOS_CORREIOS,
                    ESituacaoPostagem.RECEBIDO_AR,
                    ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL,
                    ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
                }.Contains(ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança).CartaCobranca.ProcessoAdmPostagem.SituacaoPostagemValorID));
        }

        public bool PodeCancelarCartaCobranca()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA
                && ProcessoAdministrativo != null
                && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Carta_de_Cobrança
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && (DividaAtivaCobrancaValida.ControlePagamentoValido?.Pagamento?.Titulo == null
                || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento()
                || DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                && (DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmPostagem == null
                || new[] { ESituacaoPostagem.NÃO_POSTADO, ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO }.Contains(DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmPostagem.SituacaoPostagemValorID));
        }

        public bool PodePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaCartaDeCobranca()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.MemoriasDeCalculos.Any()
                && !DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmDocumentoID.HasValue;
        }

        internal void VerificaSePodeCancelarCartaCobranca()
        {
            if (DividaAtivaCobrancaValida.SituacaoPagamentoValorID.HasValue)
            {
                DividaAtivaCobrancaValida.VerificaSeEstaComSituacaoDePagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO);
                if (!DividaAtivaCobrancaValida.EhValido) AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
            }

            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            VerificaSePodeCancelarCartaCobrancaPorPostagem();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void CancelarCartaCobranca(int usuarioID)
        {
            VerificaSePodeCancelarCartaCobranca();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.Cancelar(usuarioID);
            if (DividaAtivaCobrancaValida.EhValido)
            {
                AtualizarSituacao(ESituacaoDividaAtiva.GERADO, usuarioID);
                AdicionarHistorico(EAcaoDividaAtiva.Carta_de_Cobrança_Cancelada, usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
        }

        internal void GerarCartaDeCobranca(DividaAtivaCobranca cobranca, int usuarioID)
        {
            VerificaSePodeGerarCartaDeCobranca();
            if (!EhValido) return;

            cobranca.VerificaSeCobrancaEhDoTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
            if (!cobranca.EstadoValidoCobranca(DataRecebimento))
            {
                AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return;
            }

            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança))
            {
                CancelarCartaCobranca(usuarioID);
                if (!EhValido) return;
            }

            AdicionarCobrancaAtribuindoUltimaCobrancaValida(cobranca);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
            AdicionarHistorico(EAcaoDividaAtiva.Carta_de_Cobrança_Gerada, usuarioID);
            if (!EhValido) return;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarProcessoAdmDocumentoECriarVinculoDePostagemNaCartaDeCobranca(int processoAdmDocumentoID, int usuarioID)
        {
            VerificaSePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaCartaDeCobranca();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.CartaCobranca.InformarProcessoAdmDocumentoID(processoAdmDocumentoID);
            DividaAtivaCobrancaValida.CartaCobranca.CriarVinculoDePostagem(ProcessoAdministrativo, ObterInteressado().Pessoa, usuarioID);

            if (DividaAtivaCobrancaValida.CartaCobranca.EhValido)
            {
                AtribuirUsuarioEDataDeAtualizacao(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.CartaCobranca.ObterMensagens());
        }

        internal void VerificaSePodeGerarCartaDeCobranca()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            VerificaSeEstaComSituacao(new[] { ESituacaoDividaAtiva.GERADO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA });
            if (!EhValido) return;

            if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA))
                AdicionarQuebraDeRegra("O processo possui CDA gerada!");
            else if (PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança))
            {
                var cobrancaCarta = ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança);
                var situacoesPostagensNaoPermitidas = new[]
                {
                    ESituacaoPostagem.ENVIADO_AOS_CORREIOS,
                    ESituacaoPostagem.RECEBIDO_AR,
                    ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL,
                    ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
                };

                if (cobrancaCarta.CartaCobranca.ProcessoAdmPostagem != null && situacoesPostagensNaoPermitidas.Contains(cobrancaCarta.CartaCobranca.ProcessoAdmPostagem.SituacaoPostagemValorID))
                    AdicionarQuebraDeRegra($"Não é permitido gerar carta de cobrança para cartas com a situação de postagem igual a {string.Join(" ou ", situacoesPostagensNaoPermitidas.Select(x => x.Descricao()))}!");
            }

            VerificaSeEstaNaFase(EFaseDividaAtiva.Administrativa);

            VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca();
        }

        private void VerificaSePodeCancelarCartaCobrancaPorPostagem()
        {
            if (DividaAtivaCobrancaValida?.CartaCobranca?.ProcessoAdmPostagem == null
                || new[] { ESituacaoPostagem.NÃO_POSTADO, ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO }.Contains(DividaAtivaCobrancaValida.CartaCobranca.ProcessoAdmPostagem.SituacaoPostagemValorID)) return;

            AdicionarQuebraDeRegra("A Carta de Cobrança já foi postada!");
        }
        private void VerificaSePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaCartaDeCobranca()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA);
            if (!EhValido) return;

            DividaAtivaCobrancaValida.VerificaSePossuiMemoriaDeCalculo();
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
                return;
            }

            DividaAtivaCobrancaValida.CartaCobranca.VerificaSePodeInformarProcessoAdmDocumento();
            if (DividaAtivaCobrancaValida.CartaCobranca.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.CartaCobranca.ObterMensagens());
        }
    }
}