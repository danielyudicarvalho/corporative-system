namespace Application.ViewModel.Processo.Administrativo
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ArquivarDesarquivarProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Motivo:")]
        public int? ProcessoMotivoID { get; set; }
        public List<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Justificativa:"), AllowHtml]
        public string Descricao { get; set; }
    }
}