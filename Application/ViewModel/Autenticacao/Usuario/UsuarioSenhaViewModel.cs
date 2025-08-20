namespace Application.ViewModel.Autenticacao.Usuario
{
    using Base;
    using System;
    using Commons.Util;
    using System.ComponentModel.DataAnnotations;
    public class UsuarioSenhaViewModel : BaseViewModel
    {
        public int UsuarioID { get; set; }
        public string UrlRetorno { get; set; }
        public Guid Codigo { get; set; }

        [Required(ErrorMessage = "Informe a senha atual."), Display(Name = "Senha atual ou recebida por e-mail:")]
        public string SenhaAtual { get; set; }

        [Required(ErrorMessage = "Informe a nova senha.")]
        [Display(Name = "Nova senha:")]
        [StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        [RegularExpression(Util.Senha.ExpressaoRegularValidacao, ErrorMessage = "Senha não atende os requisitos mínimos!")]
        public string Senha { get; set; }

        [Compare("Senha", ErrorMessage = "Senha de confirmação não confere com a Nova senha.")]
        [Required(ErrorMessage = "Informe a nova senha.")]
        [Display(Name = "Confirmar nova senha:")]
        public string ContraSenha { get; set; }
    }
}