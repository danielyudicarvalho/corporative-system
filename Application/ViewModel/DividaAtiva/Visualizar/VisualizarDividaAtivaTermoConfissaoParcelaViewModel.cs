namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    public class VisualizarDividaAtivaTermoConfissaoParcelaViewModel
    {
        public int DividaAtivaTermoConfissaoParcelaID { get; set; }
        public int DividaAtivaTermoConfissaoID { get; set; }
        public int Numero { get; set; }
        public int? BoletoID { get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public decimal? ValorDesconto { get; set; }
        public decimal? ValorPago { get; set; }
        public decimal ValorAtualizado => Valor - ValorDesconto ?? 0;
        public DateTime DataVencimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public ESituacaoBoleto? SituacaoBaixaValorID { get; set; }
        public ESituacaoDividaAtivaTermoConfissaoParcela SituacaoValorID { get; set; }
        public bool PodeImprimirBoleto { get; internal set; }
        public bool PodeGerarBoleto { get; internal set; }
        public bool PodeGerarBoletoIndependenteDaParcelaAnterior { get; internal set; }
        public bool ParcelaEstaAtrasada { get; protected set; }


    }
}