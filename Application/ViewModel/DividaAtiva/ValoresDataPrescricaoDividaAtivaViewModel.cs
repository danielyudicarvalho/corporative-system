namespace Application.ViewModel.DividaAtiva
{
    using Base;
    using System;

    public class ValoresDataPrescricaoDividaAtivaViewModel : BaseViewModel
    {
        public decimal ValorOriginal { get; set; }
        public decimal ValorCorrigido { get; set; }
        public decimal ValorDevido { get; set; }
        public DateTime DataPrescricao { get; set; }
    }
}