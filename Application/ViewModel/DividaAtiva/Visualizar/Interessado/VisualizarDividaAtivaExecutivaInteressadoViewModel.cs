namespace Application.ViewModel.DividaAtiva.Visualizar.Interessado
{
    using System;
    using Financeiro.Boleto;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    public class VisualizarDividaAtivaExecutivaInteressadoViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public int DividaAtivaID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public string NumeroProcessoJudicial { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public ESituacaoDividaAtivaExecutiva SituacaoValorID { get; set; }
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public VisualizarBoletoViewModel BoletoAcaoJudicial { get; set; }
        public VisualizarBoletoViewModel BoletoHonorarios { get; set; }
    }
}
