namespace Application.ViewModel.Anuidade.Imprimir
{
    using System;
    public class ImpressaoAnuidadeParcelaViewModel
    {
        public int NumeroParcela { get; set; }
        public int BoletoID { get; set; }
        public DateTime DataVencimento { get; set; }
        public bool EstaPago { get; set; }
    }
}