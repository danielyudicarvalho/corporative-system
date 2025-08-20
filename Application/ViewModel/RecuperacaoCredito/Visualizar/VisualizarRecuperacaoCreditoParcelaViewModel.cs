namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarRecuperacaoCreditoParcelaViewModel
    {
        public int RecuperacaoCreditoParcelaID { get; set; }
        public decimal Valor { get; set; }
        public int NumeroParcela { get; set; }
        public DateTime DataVencimento { get; set; }
        public decimal? ValorPago { get; set; }
        public DateTime? DataPagamento { get; set; }
        public ETipoRecuperacaoCreditoParcela TipoParcelaValorID { get; set; }
        public ESituacaoBaixaRecuperacaoCredito? SituacaoBaixaValorID { get; set; }
        public DateTime? DataValidadeBaixaManual { get; set; }
        public DateTime? DataBaixaManual { get; set; }
        public int? BoletoID { get; set; }
        public bool PodeImprimirBoleto { get; internal set; }
        public bool PodeGerarBoleto { get; internal set; }
        public bool PodeRealizarBaixaManual { get; internal set; }

        public string ObterSituacaoBaixa()
        {
            var str = SituacaoBaixaValorID.Descricao();
            if (SituacaoBaixaValorID == ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL)
                str += $" (Válida até {DataValidadeBaixaManual.DateToStr()})";
            return str;
        }
    }
}