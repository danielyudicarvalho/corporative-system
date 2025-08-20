namespace Application.ViewModel.RecuperacaoCredito.Passo3
{
    using System;

    public class RecuperacaoCreditoPasso3ParcelaViewModel
    {
        public int Numero { get; set; }
        public DateTime DataVencimento { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorJurosMora { get; set; }
    }
}