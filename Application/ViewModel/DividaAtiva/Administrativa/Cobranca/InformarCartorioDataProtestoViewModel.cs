namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class InformarCartorioDataProtestoViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Data do Protesto:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataProtesto { get; set; }

        [Display(Name = "Cartório:")]
        [Required(ErrorMessage = "Informe o Cartório!")]
        public int? CartorioID { get; set; }
    }
}