namespace Application.ViewModel.Receituario.ConsultaPublica
{
    using Base;
    using BlocoReceitaAgronomica;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaPublicaNumeroBlocoReceitaAgronomicaViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número da ART:")]
        public string NumeroArt { get; set; }

        [Display(Name = "Número da Receita:")]
        public string NumeroReceita { get; set; }

        public List<ResultadoConsultaNumeroBlocoReceitaAgronomicaViewModel> Numeros { get; set; } = new List<ResultadoConsultaNumeroBlocoReceitaAgronomicaViewModel>();

        internal void EstadoValido()
        {
            ValidarCaptcha(ValorCaptcha);
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(NumeroReceita) && string.IsNullOrWhiteSpace(NumeroArt))
                AdicionarQuebraDeRegra("Informe ao menos um campo para pesquisar!");
        }
    }
}