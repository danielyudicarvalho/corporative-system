
namespace Application.ViewModel.Processo.Administrativo.Documento.Assinatura
{
    using System.ComponentModel.DataAnnotations;
    public class InformarTextoAssinaturaDocumentoProcessoAdmViewModel
    {
        public int ProcessoAdmControleAssinaturaID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Informação da assinatura:")]
        [Required(ErrorMessage = "Campo obrigatório!")]
        [StringLength(120,ErrorMessage = "120 é  o maximo de caracteres permitidos!")]
        public string InformacaoAssinatura { get; set; }

    }
}
