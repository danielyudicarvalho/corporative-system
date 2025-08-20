using System;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Cadastro.Pessoa
{
    public enum SituacaoViewCadastroUsuario
    {
        AguardandoPreenchimentoCPF = 1,
        NaoPossuiCadastro = 2,
        PossuiPessoaFisica = 3,
        PossuiUsuario = 4
    }

    [Serializable]
    public class CadastroUsuarioViewModel : BaseViewModel
    {
        [Display(Name = "Pessoa Jurídica:")]
        public string DescricaoEmpresa { get; set; }

        public SituacaoViewCadastroUsuario SituacaoViewCadastroUsuario { get; set; }

        [Display(Name = "CPF:")]
        [Required(ErrorMessage = "Informe o Cpf!")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        [Required(ErrorMessage = "Informe o Nome do Usuário Responsável!")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:")]
        [EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        [Required(ErrorMessage = "Informe o E-mail!")]
        public string Email { get; set; }
    }
}