namespace Application.ViewModel.Processo.Administrativo.NovoAlterar
{
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class NovoProcessoAdmMonitorViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Monitor:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? UsuarioID { get; set; }
    }
}