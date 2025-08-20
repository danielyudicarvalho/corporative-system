namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class VisualizarRecuperacaoCreditoDividaAtivaViewModel
    {
        public int RecuperacaoCreditoDividaAtivaID { get; set; }
        public int Ano { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public ETipoCobrancaDividaAtivaRecuperacaoCredito? TipoCobrancaValorID { get; set; }
        public string NumeroCDA { get; set; }
        public DateTime? DataEmissaoCDA { get; set; }
        public string NumeroProcesso { get; set; }
        public decimal ValorInicialDevido { get; set; }
        public decimal ValorAtualizado { get; set; }
        public decimal ValorJurosMora { get; set; }
        public decimal ValorTotalDevido { get; set; }
        public string Observacao { get; set; }
        public string NumeroAcaoExecucaoFiscal { get; set; }
        public int? PrimeiraAnuidade { get; set; }
        public int? SegundaAnuidade { get; set; }
        public ESituacaoRecuperacaoCreditoDividaAtiva SituacaoValorID { get; set; }
    }
}