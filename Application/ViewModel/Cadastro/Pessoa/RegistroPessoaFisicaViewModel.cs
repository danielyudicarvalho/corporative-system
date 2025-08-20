using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Pessoa
{
    public class RegistroPessoaFisicaViewModel
    {
        [Display(Name = "CPF:")]
        [Required(ErrorMessage = "Informe o CPF!")]
        [StringLength(15, ErrorMessage = "Máximo 15 caracteres!")]
        public string CpfCnpj { get; set; }
    }
}