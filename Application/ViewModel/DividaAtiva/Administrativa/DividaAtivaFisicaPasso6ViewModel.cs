namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public class DividaAtivaFisicaPasso6ViewModel : DividaAtivaAdmFisicaPassoViewModel
    {
        [Display(Name = "Foi Enviado Para Protesto?")]
        public bool FoiEnviadoParaProtesto { get; set; }

        [Display(Name = "Data do Envio para Protesto:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataEnvio { get; set; }

        [Display(Name = "Data do Protesto:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataProtesto { get; set; }

        [Display(Name = "Cartório:")]
        [Required(ErrorMessage = "Informe o Cartório!")]
        public int? CartorioID { get; set; }
        public List<SelectListItem> Cartorios { get; set; }
    }
}