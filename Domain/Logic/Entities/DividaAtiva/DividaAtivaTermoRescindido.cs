namespace Domain.Logic.Entities.DividaAtiva
{
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using TermoConfissao;
    using static System.DateTime;

    public partial class DividaAtiva
    {
        public DividaAtiva(DividaAtivaTermoConfissao termoConfissao, int usuarioID)
        {
            TermoConfissaoRescindido = new DividaAtivaTCRescindido(termoConfissao, usuarioID);

            ProcessoAdministrativoID = termoConfissao.ProcessoAdministrativoID;
            ProcessoAdministrativo = termoConfissao.ProcessoAdministrativo;
            DataRecebimento = Now;
            SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            FaseValorID = EFaseDividaAtiva.Administrativa;
            TipoProcessoValorID = ETipoProcessoDividaAtiva.Termo_de_Confissão;
            ConfigurarCamposInsercao(usuarioID);

            AdicionarHistorico(EAcaoDividaAtiva.Gerado, usuarioID);
            AtribuirSituacaoEmDividaAtivaECancelarFinanceiroNaoPagoParaDividaAtivaTermoConfissao(usuarioID);

        }

        private void AtribuirSituacaoEmDividaAtivaECancelarFinanceiroNaoPagoParaDividaAtivaTermoConfissao(int usuarioID)
        {
            TermoConfissaoRescindido.DividaAtivaTermoConfissao.AtribuirSituacaoEmDividaAtivaECancelarFianceiroNaoPago(usuarioID);
            if (TermoConfissaoRescindido.DividaAtivaTermoConfissao.EhValido) return;

            AdicionarQuebrasDeRegra(TermoConfissaoRescindido.DividaAtivaTermoConfissao.ObterMensagens());
        }

        internal void EstadoValidoGerarDividaTermoRescindido()
        {
            EstadoValido();

            if (!EhValido) return;

            if (TermoConfissaoRescindido?.DividaAtivaTermoConfissao == null)
            {
                AdicionarQuebraDeRegra("Termo de confissão não foi informado!");
                return;
            }

            if (TermoConfissaoRescindido.EstadoValido()) return;

            AdicionarQuebrasDeRegra(TermoConfissaoRescindido.ObterMensagens());
        }

    }
}