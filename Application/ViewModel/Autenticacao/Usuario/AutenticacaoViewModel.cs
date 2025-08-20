using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Autenticacao.Usuario
{
    public class AutenticacaoViewModel
    {
        [Required(ErrorMessage = "Informe o CPF para o acesso"), Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Required(ErrorMessage = "Informe sua senha."), Display(Name = "Senha:"), StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }
    }
}