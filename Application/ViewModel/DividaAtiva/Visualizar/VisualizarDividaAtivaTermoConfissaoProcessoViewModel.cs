namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;

    public class VisualizarDividaAtivaTermoConfissaoProcessoViewModel
    {
        public int DividaAtivaID { get; set; }
        public int? DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public ESituacaoDividaAtiva SituacaoValorID { get; set; }
    }
}