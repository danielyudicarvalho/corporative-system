namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;
    public partial class DividaAtiva
    {
        public bool PodeGerarTermoInscricao()
        {
            return FaseValorID == EFaseDividaAtiva.Administrativa
                   && ProcessoAdministrativo != null
                   && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                   && SituacaoPagamentoPermiteGerarNovaCobranca()
                   && new []{ ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA}.Contains(SituacaoValorID);
        }

        public bool PodeCancelarTermoInscricao()
        {
            return new[] { ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO,
                       ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO }.Contains(SituacaoValorID)

                                                                                                            && ProcessoAdministrativo != null
                                                                                                            && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                                                                                                            && DividaAtivaCobrancaValida != null
                                                                                                            && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                                                                                                            && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Termo_de_Inscrição
                                                                                                            && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                                                                                                            && (DividaAtivaCobrancaValida.ControlePagamentoValido?.Pagamento?.Titulo == null
                                                                                                                || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento());
        }

        public bool PodePodeInformarProcessoAdmDocumentoNoTermoDeInscricao()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.MemoriasDeCalculos.Any()
                && DividaAtivaCobrancaValida.TermoInscricao.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.PENDENTE;
        }

        internal void VerificaSePodeCancelarTermoInscricao()
        {
            if (DividaAtivaCobrancaValida.SituacaoPagamentoValorID.HasValue)
            {
                DividaAtivaCobrancaValida.VerificaSeEstaComSituacaoDePagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO);
                if (!DividaAtivaCobrancaValida.EhValido) AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
            }

            VerificaSeEstaComSituacao(new[] { ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO, ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO });
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.Termo_de_Inscrição);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void CancelarTermoInscricao(int usuarioID)
        {
            VerificaSePodeCancelarTermoInscricao();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.Cancelar(usuarioID);
            if (DividaAtivaCobrancaValida.EhValido)
            {
                var cobranca = ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição) ??
                               ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Carta_de_Cobrança);

                AtribuirUltimaCobrancaValida(cobranca);
                AtualizarSituacao(cobranca.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Notificação_de_Inscrição ? ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA : ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, usuarioID);
                AdicionarHistorico(EAcaoDividaAtiva.Termo_de_Inscrição_Cancelado, usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
        }

        internal void GerarTermoInscricao(DividaAtivaCobranca cobranca, int usuarioID)
        {
            VerificaSePodeGerarTermoInscricao();

            if (!EhValido) return;

            cobranca.VerificaSeCobrancaEhDoTipo(ETipoCobrancaDividaAtiva.Termo_de_Inscrição);
            if (!cobranca.EstadoValidoCobranca(DataRecebimento))
            {
                AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return;
            }

            AdicionarCobrancaAtribuindoUltimaCobrancaValida(cobranca);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO;
            AdicionarHistorico(EAcaoDividaAtiva.Termo_de_Inscrição_Gerado, usuarioID);
            if (!EhValido) return;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }
        internal void VerificaSePodeGerarTermoInscricao()
        {
            VerificaSeEstaNaFase(EFaseDividaAtiva.Administrativa);
            VerificaSeEstaComSituacao(new []{ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA,ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA});
            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(new []{ETipoCobrancaDividaAtiva.Notificação_de_Inscrição,ETipoCobrancaDividaAtiva.Carta_de_Cobrança});
            VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca();
            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();

            if (!EhValido) return;

            //if (DividaAtivaCobrancaValida.NotificacaoInscricao != null)
            //{
            //    //DividaAtivaCobrancaValida.NotificacaoInscricao.VerificaSePodeGerarTermoDeInscricao();

            //    //if (!DividaAtivaCobrancaValida.NotificacaoInscricao.EhValido)
            //    //    AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.NotificacaoInscricao.ObterMensagens());
            //}

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            
            if (ProcessoAdministrativo.EhValido) return;
            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void VerificaSePodeInformarProcessoAdmDocumentoNoTermoDeInscricao()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO);
            if (!EhValido) return;

            DividaAtivaCobrancaValida.VerificaSePossuiMemoriaDeCalculo();
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
                return;
            }

            DividaAtivaCobrancaValida.TermoInscricao.VerificaSePodeInformarProcessoAdmDocumento();
            if (DividaAtivaCobrancaValida.TermoInscricao.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.TermoInscricao.ObterMensagens());
        }
    }
}