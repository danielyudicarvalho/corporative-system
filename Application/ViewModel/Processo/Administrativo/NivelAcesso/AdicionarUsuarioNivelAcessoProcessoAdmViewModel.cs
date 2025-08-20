using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Processo.Administrativo.NivelAcesso
{
    public class AdicionarUsuarioNivelAcessoProcessoAdmViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Usuários:")]
        [Required(ErrorMessage = "Informe ao menos um usuário!")]
        public IList<int> IdsUsuario { get; set; }
    }
}
