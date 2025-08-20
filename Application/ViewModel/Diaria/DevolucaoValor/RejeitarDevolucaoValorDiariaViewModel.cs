namespace Application.ViewModel.Diaria.DevolucaoValor
{
    using Base;
    using System;
    using System.Web.Mvc;
    using System.ComponentModel.DataAnnotations;
    public class RejeitarDevolucaoValorDiariaViewModel : BaseViewModel
    {
        public Guid Id  { get; set; }

        [Display(Name = "Motivo:")]
        [Required(ErrorMessage = "Informe o motivo!")]
        public int? DiariaMotivoRejeicaoID { get; set; }

        [Display(Name = "Justificativa:"), AllowHtml]
        [Required(ErrorMessage = "Informe a justificativa!")]
        public string JustificativaRejeicao { get; set; }

        [Display(Name = "Observação:"), AllowHtml]
        public string ObservacaoRejeicao { get; set; }
    }
}
