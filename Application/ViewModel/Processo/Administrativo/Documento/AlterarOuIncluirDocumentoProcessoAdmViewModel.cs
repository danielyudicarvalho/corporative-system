namespace Application.ViewModel.Processo.Administrativo.Documento
{
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class AlterarOuIncluirDocumentoProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdmDocumentoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Texto do Documento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Texto { get; set; }

        [Display(Name = "Nome do Documento:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(100, ErrorMessage = "O {0} deve possuir no máximo {2} caracteres.")]
        public string Titulo { get; set; }
    }
}
