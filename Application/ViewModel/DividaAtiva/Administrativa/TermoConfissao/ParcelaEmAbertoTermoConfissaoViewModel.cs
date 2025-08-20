namespace Application.ViewModel.DividaAtiva.Administrativa.TermoConfissao
{
    using System;
    using System.ComponentModel.DataAnnotations;
    public class ParcelaEmAbertoTermoConfissaoViewModel
    {
        [Display(Name = "Valor:")]
        public decimal Valor { get; set; }

        [Display(Name = "Valor:")]
        public decimal ValorCorrigido { get; set; }

        [Display(Name = "Número Parcela:")]
        public int NumeroParcela { get; set; }

        [Display(Name = "Data Vencimento:")]
        public DateTime DataVencimento { get; set; }
    }
}
