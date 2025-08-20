namespace Application.ViewModel.Anuidade.Cobranca.Gerar.Individual
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class GerarCobrancaIndividualAnuidadeParcelaProfissionalViewModel
    {
        public int NumeroParcela { get; set; }
        public DateTime DataVencimento { get; set; }
        public decimal ValorDevido { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal ValorPago { get; set; }
        public ESituacaoBaixaAnuidade? SituacaoBaixaValorID { get; set; }
    }
}