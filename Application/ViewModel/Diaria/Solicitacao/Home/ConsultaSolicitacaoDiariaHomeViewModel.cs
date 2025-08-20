namespace Application.ViewModel.Diaria.Solicitacao.Home
{
    using Base;
    using Manutencao;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class ConsultaSolicitacaoDiariaHomeViewModel : BaseViewModel
    {
        public int? QtdLimiteParaPrestacaoConta { get; set; }
        public int? QtdLimiteParaDevolucaoValor { get; set; }

        public List<ResultadoConsultaDiariaSolicitacaoViewModel> SolicitacoesAguardandoPrestacaoContas { get; set; } = new List<ResultadoConsultaDiariaSolicitacaoViewModel>();
        public List<ResultadoConsultaDiariaSolicitacaoViewModel> SolicitacoesAguardandoDevolucaoValores { get; set; } = new List<ResultadoConsultaDiariaSolicitacaoViewModel>();

        public bool PrazoPrestacaoContasVenceu(DateTime? data)
        {
            return QtdLimiteParaPrestacaoConta.HasValue && data.HasValue && data.Value.AddDays(QtdLimiteParaPrestacaoConta.Value) < Today;
        }

        public bool PrazoDevolucaoValoresVenceu(DateTime? data)
        {
            return QtdLimiteParaDevolucaoValor.HasValue && data.HasValue && data.Value.AddDays(QtdLimiteParaDevolucaoValor.Value) < Today;
        }
    }
}