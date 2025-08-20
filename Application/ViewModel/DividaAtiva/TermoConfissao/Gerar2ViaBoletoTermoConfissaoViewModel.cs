namespace Application.ViewModel.DividaAtiva.TermoConfissao
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class Gerar2ViaBoletoTermoConfissaoViewModel : BaseViewModel
    {
        public int DividaAtivaTermoConfissaoID { get; set; }
        public int Numero { get; set; }

        [Display(Name = "Data de Vencimento")]
        [Required(ErrorMessage = "Informe a Data de Vencimento!")]
        public DateTime? DataVencimento { get; set; }
    }
}
