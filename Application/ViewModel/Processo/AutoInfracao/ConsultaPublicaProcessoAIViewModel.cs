namespace Application.ViewModel.Processo.AutoInfracao
{
    using Base;
    using Commons.Util;
    using Manutencao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;

    public class ConsultaPublicaProcessoAIViewModel : BaseViewModel
    {
        public ConsultaPublicaProcessoAIViewModel()
        {
            Processos = new List<ResultadoConsultaProcessoAutoInfracaoViewModel>();
        }

        [Display(Name = "Verificação de segurança:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ do Autuado:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpjAutuado { get; set; }

        public IEnumerable<ResultadoConsultaProcessoAutoInfracaoViewModel> Processos { get; set; }
        public VisualizarProcessoAutoInfracaoViewModel Processo { get; set; }

        public void EstadoValidoConsulta()
        {
            ValidarCaptcha(ValorCaptcha);
            if (!EhValido) return;

            NumeroProtocolo = NumeroProtocolo.RemoveMascara();
            if (string.IsNullOrWhiteSpace(NumeroProtocolo))
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>Número do Protocolo</strong>!");
        }

        public void EstadoValidoConsultaDetalhada()
        {
            EstadoValidoConsulta();
            if (!EhValido) return;

            CpfCnpjAutuado = CpfCnpjAutuado.RemoveMascara();
            if (string.IsNullOrWhiteSpace(CpfCnpjAutuado))
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>CPF/CNPJ do Autuado</strong>!");
        }
    }
}