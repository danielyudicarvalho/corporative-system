namespace Application.ViewModel.DividaAtiva.Administrativa.Passo2
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class DividaAtivaFisicaPasso2ViewModel
    {
        [Display(Name = "Exercício:")]
        public int? ExercicioAnuidade { get; set; }

        [Display(Name = "Valor Devido:")]
        public decimal? ValorDevidoAnuidade { get; set; }

        public List<DividaAtivaAnuidadeFisicaPasso2ViewModel> Anuidades { get; set; } = new List<DividaAtivaAnuidadeFisicaPasso2ViewModel>();
    }
}