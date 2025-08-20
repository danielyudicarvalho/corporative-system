namespace Application.ViewModel.Processo.Administrativo
{
    using Administracao;
    using Autenticacao.Usuario;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class TramitarProcessoAdmViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Área Destino:"), Required(ErrorMessage = "Informe a Área de destino!")]
        public int? AreaOrigemID { get; set; }
        public List<AreaViewModel> Areas { get; set; } = new List<AreaViewModel>();

        [Display(Name = "Deseja adicionar seu usuário para monitorar este processo?")]
        public bool DesejaAcompanharOProcesso { get; set; }

        [Display(Name = "Deseja enviar e-mail para informar a área de destino?")]
        public bool EnviarEmail { get; set; }
        public List<VisualizarUsuarioViewModel> Usuarios { get; set; } = new List<VisualizarUsuarioViewModel>();
    }
}