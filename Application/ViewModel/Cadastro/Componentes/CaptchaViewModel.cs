using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Componentes
{
    public class CaptchaViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }
    }
}