namespace Domain.Logic.Entities.DividaAtiva
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System.Linq;
    public partial class DividaAtiva
    {
        public bool PodeEnviarProcessoParaCADIN()
        {
            return SituacaoPermiteEnvioAoCADIN()
                && SituacaoPagamentoPermiteGerarNovaCobranca()
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        internal bool SituacaoPermiteEnvioAoCADIN()
        {
            return new[] { ESituacaoDividaAtiva.GERADO, ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA, ESituacaoDividaAtiva.CDA_GERADA }.Contains(SituacaoValorID);
        }

        internal void EnviarParaCADIN(DividaAtivaCobranca cobranca, int usuarioID)
        {
            VerificaSePodeEnviarParaCADIN();
            if (!EhValido) return;

            cobranca.VerificaSeCobrancaEhDoTipo(ETipoCobrancaDividaAtiva.CADIN);
            if (cobranca.EhValido) cobranca.CADIN.CriarVinculoDePostagem(ProcessoAdministrativo, ObterInteressado().Pessoa, usuarioID);

            AdicionarCobrancaAtribuindoUltimaCobrancaValida(cobranca);
            AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN, EAcaoDividaAtiva.CADIN, usuarioID);
        }

        public bool PodeAtualizarInformacoesCADIN()
        {
            return ProcessoAdministrativo != null
                && ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && DividaAtivaCobrancaValida != null
                && DividaAtivaCobrancaValida.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA
                && DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.CADIN
                && TipoCobrancaValorIDDeAcordoComASituacaoAtual().Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID)
                && SituacaoPermiteInformarDataCADIN();
        }

        public void InformarDataCADIN(DividaAtivaCADINHistorico informarDataCADINTela, int usuarioID)
        {
            VerificaSePodeInformarDataCADIN();
            if (!EhValido) return;

            DividaAtivaCobrancaValida.InformarDataCADIN(informarDataCADINTela, usuarioID);
            if (DividaAtivaCobrancaValida.EhValido)
            {
                var dataRecebimentoAROuDataPublicacaoDiarioOficial = DividaAtivaCobrancaValida.CADIN.ObterDataRecebimentoAROuDataPublicacaoDiarioOficial();

                switch (informarDataCADINTela.TipoDataValorID)
                {
                    case ETipoDataCADIN.Inclusão when dataRecebimentoAROuDataPublicacaoDiarioOficial.HasValue && informarDataCADINTela.Data > dataRecebimentoAROuDataPublicacaoDiarioOficial.Value.AddDays(_prazoEmDiasCADINOuCartaCobranca):
                        AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.CADIN, EAcaoDividaAtiva.Atualizar_Situação, usuarioID);
                        break;
                    case ETipoDataCADIN.Exclusão when DividaAtivaCobrancaValida.SituacaoValorID != ESituacaoDividaAtivaCobranca.ATIVA:
                        AtribuirUltimaCobrancaValida(CobrancasAtivas.LastOrDefault());
                        var novaSituacao = DividaAtivaCobrancaValida == null ? ESituacaoDividaAtiva.GERADO : new[] { ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.CDA_Residual }.Contains(DividaAtivaCobrancaValida.TipoCobrancaValorID) ? ESituacaoDividaAtiva.CDA_GERADA : ESituacaoDividaAtiva.CARTA_DE_COBRANÇA_GERADA;
                        AtualizarSituacaoGerandoHistorico(novaSituacao, EAcaoDividaAtiva.Retirado_do_CADIN, usuarioID);
                        break;
                }

                return;
            }

            AdicionarQuebrasDeRegra(DividaAtivaCobrancaValida.ObterMensagens());
        }

        public bool SituacaoPermiteInformarDataCADIN()
        {
            return new[] { ESituacaoDividaAtiva.CADIN, ESituacaoDividaAtiva.AGUARDANDO_PRAZO_CADIN }.Contains(SituacaoValorID);
        }

        private void VerificaSePodeEnviarParaCADIN()
        {
            if (!SituacaoPermiteEnvioAoCADIN())
            {
                AdicionarQuebraDeRegra($"A situação {SituacaoValorID.Descricao().ToLower()} não permite envio ao CADIN!");
                return;
            }

            VerificaSeDividaAtivaCobrancaValidaPossuiBoletoNaoVencidoOuPagamento();
            if (!EhValido) return;

            ValidarInteressado();
            if (!EhValido) return;

            VerificaSeInteressadoPossuiRestricaoQueImpecaGerarcaoDeCobranca();
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void VerificaSePodeInformarDataCADIN()
        {
            if (!SituacaoPermiteInformarDataCADIN())
            {
                AdicionarQuebraDeRegra($"A situação {SituacaoValorID.Descricao().ToLower()} não permite atualizar informações do CADIN!");
                return;
            }

            VerificaSePodeRetirarProcessoCADINOuAtualizarInformacoesCADIN();
        }
        private void VerificaSePodeRetirarProcessoCADINOuAtualizarInformacoesCADIN()
        {
            VerificaSeDividaAtivaCobrancaValidaEstaComSituacaoAtivaComTipoValido(ETipoCobrancaDividaAtiva.CADIN);
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
    }
}