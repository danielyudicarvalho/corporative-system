namespace Application.ViewModel.DividaAtiva.Administrativa.Passo2
{
    using Base;
    using System;

    public class DividaAtivaAnuidadeFisicaPasso2ViewModel : BaseViewModel
    {
        public int DividaAtivaAnuidadeID { get; set; }
        public int ExercicioAnuidade { get; set; }
        public decimal ValorCorrigido { get; set; }
        public decimal ValorDevidoAnuidade { get; set; }
        public DateTime DataPrescricao { get; set; }
        public DateTime DataRecebimento { get; set; }
    }
}