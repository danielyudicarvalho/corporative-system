namespace Application.ViewModel.Processo.Administrativo.ConsultaPublica
{
    using Base;
    using Commons.Util;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;

    public class ConsultaPublicaProcessoPublicoInternoViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string CpfCnpj { get; set; }

        public VisualizarProcessoAdministrativoViewModel ProcessoAdministrativo { get; set; }

        public void EstadoValidoPesquisar()
        {
            ValidarCaptcha(ValorCaptcha);
            if (!EhValido) return;

            NumeroProtocolo = NumeroProtocolo.RemoveMascara();
            if (string.IsNullOrWhiteSpace(NumeroProtocolo))
                AdicionarQuebraDeRegra("Informe o <strong>Número do Protocolo</strong>!");

            CpfCnpj = CpfCnpj.RemoveMascara();
            if (string.IsNullOrWhiteSpace(NumeroProtocolo))
                AdicionarQuebraDeRegra("Informe o <strong>CPF/CNPJ</strong>!");
        }
    }
}