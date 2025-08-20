namespace Application.ViewModel.Diaria.Cotacao
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using ViewModel.Diaria.Manutencao.Cotacao.AguardandoAutorizacao;

    public class RejeitarEmissaoPassagemDiariaViewModel : ConsultaCotacaoAguardandoAutorizacaoViewModel
    {
        public Guid Codigo { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DiariaMotivoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }
    }
}