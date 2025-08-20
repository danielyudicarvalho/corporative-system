namespace Application.ViewModel.Diaria.Solicitacao.Autorizacao
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class IndeferirDiariaReembolsoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int DiariaReembolsoID { get; set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string Beneficiario { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Informe o Motivo!")]
        public int? DiariaMotivoIndeferimentoID { get; set; }
        public List<SelectListItem> MotivosIndeferimento { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), AllowHtml, Required(ErrorMessage = "Informe a Justificativa!")]
        public string JustificativaIndeferimento { get; set; }
    }
}