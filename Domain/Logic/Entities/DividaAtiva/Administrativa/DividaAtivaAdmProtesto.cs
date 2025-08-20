namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System;
    using System.Linq;

    public partial class DividaAtiva
    {
        public bool PodeEnviarParaProtesto()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.CDA_GERADA
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.CDA
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && (DividaAtivaCobrancaValida.ControlePagamentoValido?.Pagamento?.Titulo == null || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento() || DividaAtivaCobrancaValida.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        public bool PodeInformarDataPagamentoCartorio()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Protesto
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && (DividaAtivaCobrancaValida.ControlePagamentoValido?.Pagamento?.Titulo == null || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento() || DividaAtivaCobrancaValida.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        public bool PodeInformarCartorioEDataProtesto()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO
                && !DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio.HasValue
                && (DividaAtivaCobrancaValida?.ControlePagamentoValido?.Pagamento?.Titulo == null || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento() || DividaAtivaCobrancaValida.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO);
        }


        public bool PodeCancelarProtesto()
        {
            return new[] { ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO,
                       ESituacaoDividaAtiva.EM_PROTESTO }.Contains(SituacaoValorID)

                   && ProcessoAdministrativo != null
                   && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                   && DividaAtivaCobrancaValida != null
                   && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                   && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Protesto
                   && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                   && (DividaAtivaCobrancaValida.ControlePagamentoValido?.Pagamento?.Titulo == null
                       || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento());
        }


        internal void EnviarParaProtesto(DateTime dataEnvioProtesto, int usuarioID)
        {
            VerificaSePodeEnviarParaProtesto();
            if (!EhValido) return;

            GerarCobrancaProtesto(dataEnvioProtesto, usuarioID);
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO, EAcaoDividaAtiva.Enviado_Para_Protesto, usuarioID);
        }

        internal void InformarCartorioEDataProtesto(DateTime dataProtesto, int cartorioID, int usuarioID)
        {
            VerificaSePodeInformarCartorioEDataProtesto();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.CertidaoDividaAtiva.InformarCartorioEDataProtesto(dataProtesto, cartorioID, usuarioID);
            if (DividaAtivaCobrancaValida.CertidaoDividaAtiva.EhValido)
            {
                AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.EM_PROTESTO, EAcaoDividaAtiva.Protestado, usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.CertidaoDividaAtiva.ObterMensagens());
        }

        internal void InformarDataPagamentoCartorio(DateTime dataPagamentoCartorio, int usuarioID)
        {
            VerificaSePodeInformarDataPagamentoCartorio();
            if (!EhValido) return;

            InformarDataPagamentoCartorioNaCobrancaValida(dataPagamentoCartorio, usuarioID);
            if (!EhValido) return;

            DividaAtivaCobrancaValida.AtribuirSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO, usuarioID);

            AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.ARQUIVADO, EAcaoDividaAtiva.Pagamento_Informado_Em_Cartório, usuarioID);
        }

        internal void CancelarProtesto(int usuarioID)
        {
            VerificaSePodeCancelarProtesto();
            if (!EhValido) return;


            var cda = DividaAtivaCobrancaValida.CertidaoDividaAtiva.Clone();
            cda.Cancelar(usuarioID);
            if (!cda.EhValido)
            {
                AdicionarQuebrasDeRegra(cda.ObterMensagens());
                return;
            }

            DividaAtivaCobrancaValida.Cancelar(usuarioID);
            if (!DividaAtivaCobrancaValida.EhValido)
            {
                AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
                return;
            }

            DividaAtivaCobrancaValida.CertidaoDividaAtiva = cda;

            var cobranca = ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA) ??
                           ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA_Residual);

            AtribuirUltimaCobrancaValida(cobranca);
            AtualizarSituacao(ESituacaoDividaAtiva.CDA_GERADA, usuarioID);
            AdicionarHistorico(EAcaoDividaAtiva.Protesto_Cancelado, usuarioID);

        }

        private void VerificaSePodeCancelarProtesto()
        {
            VerificaSeEstaComSituacao(new []{ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO,ESituacaoDividaAtiva.EM_PROTESTO});
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.Protesto);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }


        private void VerificaSePodeEnviarParaProtesto()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.CDA_GERADA);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.CDA);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void GerarCobrancaProtesto(DateTime dataEnvioProtesto, int usuarioID)
        {
            var cobrancaProtesto = new DividaAtivaCobranca(ETipoCobrancaDividaAtiva.Protesto, FaseValorID, DividaAtivaCobrancaValida.CertidaoDividaAtiva, ObterProximaOrdemParaGerarCobranca(), usuarioID);
            cobrancaProtesto.InformarDataEnvioProtesto(dataEnvioProtesto, usuarioID);
            if (cobrancaProtesto.EhValido)
            {
                cobrancaProtesto.Valor = DividaAtivaCobrancaValida.Valor;
                AdicionarCobrancaAtribuindoUltimaCobrancaValida(cobrancaProtesto);
                return;
            }

            AdicionarQuebrasDeRegra(cobrancaProtesto.ObterMensagens());
        }
        private void VerificaSePodeInformarDataPagamentoCartorio()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.Protesto);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void InformarDataPagamentoCartorioNaCobrancaValida(DateTime dataPagamentoCartorio, int usuarioID)
        {
            DividaAtivaCobrancaValida.InformarDataPagamentoCartorio(dataPagamentoCartorio, usuarioID);
            if (DividaAtivaCobrancaValida.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
        }
        private void VerificaSePodeInformarCartorioEDataProtesto()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO);
            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
        }
    }
}