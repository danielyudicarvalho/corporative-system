namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using RecuperacaoCredito;
    using TermoConfissao;
    using static System.DateTime;

    public partial class DividaAtiva
    {
        public DividaAtiva(RecuperacaoCredito recuperacaoCredito, int usuarioID)
        {
            TermoConfissaoRescindido = new DividaAtivaTCRescindido(recuperacaoCredito, usuarioID);

            ProcessoAdministrativoID = recuperacaoCredito.ProcessoAdministrativoID ?? 0;
            ProcessoAdministrativo = recuperacaoCredito.ProcessoAdministrativo;
            DataRecebimento = Now;
            SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            FaseValorID = EFaseDividaAtiva.Administrativa;
            TipoProcessoValorID = ETipoProcessoDividaAtiva.Termo_de_Confissão;
            ConfigurarCamposInsercao(usuarioID);

            AdicionarHistorico(EAcaoDividaAtiva.Gerado, usuarioID);
            AtribuirSituacaoEmDividaAtivaECancelarFinanceiroNaoPagoParaRecuperacaoDeCredito(usuarioID);

        }

        private void AtribuirSituacaoEmDividaAtivaECancelarFinanceiroNaoPagoParaRecuperacaoDeCredito(int usuarioID)
        {
            TermoConfissaoRescindido.RecuperacaoCredito.AtribuirSituacaoEmDividaAtivaECancelarFianceiroNaoPago(usuarioID);
            if(TermoConfissaoRescindido.RecuperacaoCredito.EhValido) return;

            AdicionarQuebrasDeRegra(TermoConfissaoRescindido.RecuperacaoCredito.ObterMensagens());
        }

        internal void EstadoValidoGerarDividaRecuperacaoCredito()
        {
            EstadoValido();
            if (!EhValido) return;

            if (TermoConfissaoRescindido?.RecuperacaoCredito == null)
            {
                AdicionarQuebraDeRegra("Recuperação de Crédito não foi informada!");
                return;
            }

            if (TermoConfissaoRescindido.EstadoValido()) return;

            AdicionarQuebrasDeRegra(TermoConfissaoRescindido.ObterMensagens());
        }
    }
}