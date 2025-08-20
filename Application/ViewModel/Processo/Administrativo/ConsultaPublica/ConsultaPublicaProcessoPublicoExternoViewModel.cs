namespace Application.ViewModel.Processo.Administrativo.ConsultaPublica
{
    using Base;
    using Commons.Util;
    using Manutencao;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaPublicaProcessoPublicoExternoViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroProtocolo { get; set; }

        public ResultadoConsultaProcessoAdministrativoViewModel ProcessoAdministrativo { get; set; }

        public void EstadoValidoPesquisar()
        {
            ValidarCaptcha(ValorCaptcha);

            NumeroProtocolo = NumeroProtocolo.RemoveMascara();
            if (string.IsNullOrWhiteSpace(NumeroProtocolo))
                AdicionarQuebraDeRegra("Informe o <strong>Número do Protocolo</strong>!");
        }
    }
}