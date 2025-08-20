using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Correios
{
    public class ConvenioCorreiosViewModel
    {
        public int ConvenioCorreiosID { get; set; }

        [Display(Name = "Nº Contrato:")]
        [StringLength(10,ErrorMessage = "Máximo 10 caracteres!")]
        [Required(ErrorMessage = "Campo obrigratório!")]
        public string NumeroContrato { get; set; }

        [StringLength(8, ErrorMessage = "Máximo 8 caracteres!")]
        [Display(Name = "Código Administrativo:")]
        [Required(ErrorMessage = "Campo obrigratório!")]
        public string CodigoAdministrativo { get; set; }

        [StringLength(10, ErrorMessage = "Máximo 10 caracteres!")]
        [Display(Name = "Nº do cartão de postagem:")]
        [Required(ErrorMessage = "Campo obrigratório!")]
        public string CartaoPostagem { get; set; }

        [StringLength(30, ErrorMessage = "Máximo 30 caracteres!")]
        [Display(Name = "Unidade de postagem:")]
        [Required(ErrorMessage = "Campo obrigratório!")]
        public string UnidadePostagem { get; set; }
    }
}