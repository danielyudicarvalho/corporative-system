using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Processo.Administrativo;

namespace Application.ViewModel.Processo.Administrativo.Documento.Assinatura
{
    public class SolicitarAssinaturaProcessoAdmViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        public int ProcessoAdmDocumentoID { get; set; }

        [Display(Name = "Tipo da assinatura:")]
        [Required(ErrorMessage = "Informe o tipo da assinatura!")]
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }

        [Display(Name = "Usuários:")]
        [Required(ErrorMessage = "Informe ao menos um usuário!")]
        public IList<int> UsuarioIds { get; set; }

    }
}
