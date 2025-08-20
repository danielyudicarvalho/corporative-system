namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarDividaAtivaCobrancaPagamentoViewModel
    {
        public int DividaAtivaCobrancaPagamentoID { get; set; }
        public int TituloID { get; set; }
        public int? TituloHonorariosSucumbenciaID { get; set; }
        public int? DividaAtivaTermoConfissaoID { get; set; }
        public int BoletoID { get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public decimal? ValorHonorariosSucumbencia { get; set; }
        public ESituacaoBoleto SituacaoBoletoValorID { get; set; }
        public bool PodeImprimirBoleto { get; internal set; }
        public int? BoletoEmolumentoCartorioID { get; set; }
        public string NossoNumeroEmolumentoCartorio { get; set; }
        public decimal? ValorEmolumentoCartorio { get; set; }
        public ESituacaoBoleto SituacaoBoletoEmolumentoCartorioValorID { get; set; }
        public bool PodeImprimirBoletoEmolumentoCartorio { get; internal set; }
        public string PagadorFormatado { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoDividaAtivaCobrancaPagamento SituacaoValorID { get; set; }
        public bool PossuiBoletoVencido { get; internal set; }
        public DateTime? DataPagamento { get; set; }
        public VisualizarDividaAtivaTermoConfissaoViewModel DividaAtivaTermoConfissao { get; set; }

        public List<VisualizarDividaAtivaPagamentoMemoriaCalculoViewModel> MemoriasDeCalculos { get; set; } = new List<VisualizarDividaAtivaPagamentoMemoriaCalculoViewModel>();
    }
}