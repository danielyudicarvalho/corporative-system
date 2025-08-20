namespace Application.ViewModel.SistemaLegado.Art.Manutencao
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.SistemaLegado.Art.Visualizar;

    public class ConsultaPublicaArtSistemaLegadoViewModel : BaseViewModel
    {
        public VisualizarArtSistemaLegadoViewModel ART { get; set; }

        [Display(Name = "Verificação de Segurança:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Código de Verificação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string CodigoVerificacao { get; set; }

        public void ValidaConsultaPublica()
        {
            ValidarCaptcha(ValorCaptcha);
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(CodigoVerificacao))
                AdicionarQuebraDeRegra("Obrigatório informar o código de verificação!");
        }
    }
}