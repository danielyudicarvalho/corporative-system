namespace Application.ViewModel.Diaria.DevolucaoValor
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class SolicitarDevolucaoValorDiariaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Beneficiario { get; set; }

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? Valor { get; set; }

        [Display(Name = "Prazo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? PrazoDevolucao { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DiariaMotivoDevolucaoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }
    }
}