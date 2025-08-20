namespace Application.ViewModel.Anuidade.Empresa.Visualizar
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarAnuidadeEmpresaParcelaViewModel
    {
        public int NumeroParcela { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal ValorBoleto { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal ValorPago { get; set; }
        public ESituacaoBaixaAnuidade? SituacaoBaixaValorID { get; set; }
        public string NossoNumero { get; set; }
        public bool PodeRealizarBaixaManual { get; set; }

        public string SituacaoBaixa()
        {
            return !string.IsNullOrWhiteSpace(NossoNumero) ? $"{SituacaoBaixaValorID.Descricao()} <b>({NossoNumero})</b>" : SituacaoBaixaValorID.Descricao();
        }
    }
}