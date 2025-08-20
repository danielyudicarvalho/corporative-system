namespace Application.ViewModel.Diaria.Solicitacao
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class CancelarDiariaViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string JustificativaRejeicaoCorrecao { get; set; }
    }
}