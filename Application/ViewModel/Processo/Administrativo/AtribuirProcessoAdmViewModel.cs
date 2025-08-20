namespace Application.ViewModel.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations;

    public class AtribuirProcessoAdmViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Usuário:"), Required(ErrorMessage = "Informe um Usuário!")]
        public int? UsuarioAtribuicaoID { get; set; }
    }
}
