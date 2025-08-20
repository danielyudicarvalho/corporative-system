namespace Application.ViewModel.Autenticacao.Usuario
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class RecuperarSenhaViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Required(ErrorMessage = "Informe o CPF."), Display(Name = "CPF:")]
        public string Cpf { get; set; }

        public string Ip { get; set; }


        public bool EstadoValido()
        {
            ValidarCaptcha(ValorCaptcha);

            return EhValido;
        }
    }
}