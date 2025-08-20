using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Pessoa
{
    public class RegistroPessoaJuridicaViewModel
    {
        [Display(Name = "CNPJ:")]
        [Required(ErrorMessage = "Informe o CNPJ!")]
        [StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; } // 06.861.377/0001-11        
    }
}