namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Processo.Administrativo.Documento;
    using System.Linq;
    public partial class DividaAtiva
    {
        public bool PodeInformarAnexoCDA()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.CDA_GERADA
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.CDA
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && DividaAtivaCobrancaValida.CertidaoDividaAtiva != null
                && DividaAtivaCobrancaValida.CertidaoDividaAtiva.SituacaoValorID == ESituacaoCertidaoDividaAtiva.ATIVA
                && DividaAtivaCobrancaValida.CertidaoDividaAtiva.ProcessoAdmDocumento?.SituacaoValorID == ESituacaoProcessoAdmDocumento.PENDENTE
                && DividaAtivaCobrancaValida.MemoriasDeCalculos.Any();
        }

        public bool PodeGerarCDA()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO
                && FaseValorID == EFaseDividaAtiva.Administrativa
                && SituacaoPagamentoPermiteGerarNovaCobranca()
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        internal void VerificaSePodeGerarCDA()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO);
            if (!EhValido) return;

            VerificaSeEstaNaFase(EFaseDividaAtiva.Administrativa);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca();
            if (!EhValido) return;

            VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        internal void GerarCertidaoDividaAtiva(DividaAtivaCobranca dividaAtivaCobranca, int usuarioID)
        {
            VerificaSePodeGerarCDA();
            if (!EhValido) return;

            if (!dividaAtivaCobranca.EstadoValidoCDA())
            {
                AdicionarQuebrasDeRegra(dividaAtivaCobranca.ObterMensagens());
                return;
            }

            AdicionarCobrancaAtribuindoUltimaCobrancaValida(dividaAtivaCobranca);
            if (!EhValido) return;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
            AtualizarSituacao(ESituacaoDividaAtiva.CDA_GERADA, usuarioID);
            AdicionarHistorico(EAcaoDividaAtiva.CDA_Gerada, usuarioID);
        }

        internal void VerificaSePodeInformarAnexoCDA()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.CDA_GERADA);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.CDA);
            if (!EhValido) return;

            VerificaSeCDADividaAtivaCobrancaValidaEstaComSituacaoAtiva();
            if (!EhValido) return;

            VerificaSeCDADividaAtivaCobrancaValidaEstaSemProcessoAdmDocumento();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.VerificaSePossuiMemoriaDeCalculo();
            if (DividaAtivaCobrancaValida.EhValido) return;

            AdicionarMensagens(DividaAtivaCobrancaValida.ObterMensagens());
            EhValido = false;
        }

        internal void InformarAnexoCDA(ProcessoAdmDocumento processoAdmDocumento, int usuarioID)
        {
            VerificaSePodeInformarAnexoCDA();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.InformarAnexoCDA(processoAdmDocumento, usuarioID);
            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }

        public bool PodeCancelarCDA()
        {
            return new[] { ESituacaoDividaAtiva.CDA_GERADA, ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA }.Contains(SituacaoValorID)
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.CDA
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && (DividaAtivaCobrancaValida.ControlePagamentoValido?.Pagamento?.Titulo == null || DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.PossuiGuiasAtivasVencidasSemPagamento() || DividaAtivaCobrancaValida.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        internal void CancelarCDA(int usuarioID)
        {
            VerificaSePodeCancelarCDA();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.Cancelar(usuarioID);
            if (DividaAtivaCobrancaValida.EhValido) return;

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
        }

        private void VerificaSePodeCancelarCDA()
        {
            if (DividaAtivaCobrancaValida.SituacaoPagamentoValorID.HasValue)
            {
                DividaAtivaCobrancaValida.VerificaSeEstaComSituacaoDePagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO);
                if (!DividaAtivaCobrancaValida.EhValido) AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
            }
            VerificaSeEstaComSituacao(new []{ESituacaoDividaAtiva.CDA_GERADA ,ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA});
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.CDA);
            if (!EhValido) return;

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void VerificaSeCDADividaAtivaCobrancaValidaEstaComSituacaoAtiva()
        {
            if (DividaAtivaCobrancaValida?.CertidaoDividaAtiva?.SituacaoValorID == ESituacaoCertidaoDividaAtiva.ATIVA) return;

            AdicionarQuebraDeRegra("A CDA não está ativa!");
        }
        private void VerificaSeCDADividaAtivaCobrancaValidaEstaSemProcessoAdmDocumento()
        {
            if (DividaAtivaCobrancaValida?.CertidaoDividaAtiva?.ProcessoAdmDocumento?.SituacaoValorID == ESituacaoProcessoAdmDocumento.PENDENTE) return;

            AdicionarQuebraDeRegra("A CDA já possui anexo gerado!");
        }
    }
}