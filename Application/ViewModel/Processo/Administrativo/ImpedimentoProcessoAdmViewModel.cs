namespace Application.ViewModel.Processo.Administrativo
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ImpedimentoProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Informe o Motivo!")]
        public int ProcessoMotivoID { get; set; }
        public List<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Informe a Justificativa!")]
        public string Descricao { get; set; }
    }
}