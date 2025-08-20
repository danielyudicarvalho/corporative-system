namespace Application.ViewModel.Reuniao.Votacao
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class PedirVistasReuniaoViewModel : BaseViewModel
    {
        public Guid Codigo { get; set; }
        public int ReuniaoItemID { get; set; }

        [Display(Name = "Item:")]
        public string Resumo { get; set; }

        [Display(Name = "Participante:"), Required(ErrorMessage = "Campo obrigatório!")]
        public Guid? ReuniaoParticipanteCodigo { get; set; }
        public List<SelectListItem> Participantes { get; set; } = new List<SelectListItem>();
    }
}