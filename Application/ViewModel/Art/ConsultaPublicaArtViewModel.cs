namespace Application.ViewModel.Art
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;

    public class ConsultaPublicaArtViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número da ART:"), StringLength(13, ErrorMessage = "Máximo 13 caracteres!")]
        public string Numero { get; set; }

        [Display(Name = "CPF/CNPJ Contratante:"), StringLength(14, ErrorMessage = "Máximo 14 caracteres!", MinimumLength = 11)]
        public string CpfCnpjContratante { get; set; }

        public List<VisualizarArtViewModel> Arts { get; set; } = new List<VisualizarArtViewModel>();

        public void ValidaConsultaPublica()
        {
            ValidarCaptcha(ValorCaptcha);
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(Numero) && string.IsNullOrWhiteSpace(CpfCnpjContratante))
                AdicionarQuebraDeRegra("Informe o número da ART ou CPF/CNPJ do contratante");
        }
    }
}