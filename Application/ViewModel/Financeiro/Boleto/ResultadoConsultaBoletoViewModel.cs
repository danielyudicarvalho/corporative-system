namespace Application.ViewModel.Financeiro.Boleto
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class ResultadoConsultaBoletoViewModel
    {
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public bool GeradoManual { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoBoleto SituacaoValorID { get; set; }
    }
}