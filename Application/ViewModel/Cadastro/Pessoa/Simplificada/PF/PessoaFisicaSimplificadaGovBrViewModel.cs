namespace Application.ViewModel.Cadastro.Pessoa.Simplificada.PF
{
    using Commons.Util;
    using System.ComponentModel.DataAnnotations;
    public class PessoaFisicaSimplificadaGovBrViewModel : PessoaSimplificadaViewModel
    {
        [Display(Name = "CPF:")]
        [Required(ErrorMessage = "Informe o CPF.")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Informe o Nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Informe a nova senha.")]
        [Display(Name = "Nova senha:")]
        [StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        [RegularExpression(Util.Senha.ExpressaoRegularValidacao, ErrorMessage = "Senha não atende os requisitos mínimos!")]
        public string Senha { get; set; }

        [Compare("Senha", ErrorMessage = "Senha de confirmação não confere com a Nova senha.")]
        [Required(ErrorMessage = "Informe a nova senha.")]
        [Display(Name = "Confirmar nova senha:")]
        public string ContraSenha { get; set; }

        [Display(Name = "Cadastrar Usuário para pessoa?")]
        public bool GerarUsuario { get; set; }
        public bool PossuiUsuario { get; set; }
    }
}
