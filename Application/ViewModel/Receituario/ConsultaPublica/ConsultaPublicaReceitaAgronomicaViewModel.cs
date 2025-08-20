namespace Application.ViewModel.Receituario.ConsultaPublica
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Visualizar;

    public class ConsultaPublicaReceitaAgronomicaViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número da Receita:"), Required(ErrorMessage = "Informe o número da receita!")]
        public string NumeroReceita { get; set; }
        public VisualizarReceitaAgronomicaViewModel ReceitaViewModel { get; set; }
    }
}
