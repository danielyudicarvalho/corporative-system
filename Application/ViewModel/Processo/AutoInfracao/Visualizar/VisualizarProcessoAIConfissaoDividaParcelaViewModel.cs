namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarProcessoAIConfissaoDividaParcelaViewModel
    {
        public int Numero { get; set; }
        public string NossoNumero { get; set; }
        public int? BoletoID { get; set; }
        public int? PagadorPessoaID { get; set; }
        public string SituacaoBoleto { get; set; }
        public DateTime DataVencimento { get; set; }
        public decimal Valor { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal? ValorPago { get; set; }
        public bool ParcelaEstaPaga { get; set; }
        public int TituloID { get; set; }
        public bool ParcelaEstaAtrasada { get; set; }
        public bool PodeAlterarNossoNumeroOuInformarQuitacao { get; set; }
        public bool PodeGerarSegundaViaBoleto { get; set; }
        public bool PodeImprimirBoleto { get; set; }
        public bool PodeGerarBoleto { get; protected set; }
        public ESituacaoProcessoAIConfissaoDivida SituacaoValorID { get; set; }
    }
}