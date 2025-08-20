namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public string NumeroProcessoJudicial { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public int? OrgaoJulgadorID { get; set; }
        public string DescricaoOrgaoJulgador { get; set; }
        public ETipoProcessoDividaAtiva? TipoProcessoValorID { get; set; }
        public ESituacaoDividaAtivaExecutiva SituacaoValorID { get; set; }

        public VisualizarDividaAtivaCobrancaViewModel Cobranca { get; set; }
    }
}