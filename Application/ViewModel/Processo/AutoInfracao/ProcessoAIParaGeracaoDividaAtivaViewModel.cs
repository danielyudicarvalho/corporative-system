namespace Application.ViewModel.Processo.AutoInfracao
{
    using Base;
    using Manutencao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ProcessoAIParaGeracaoDividaAtivaViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ Autuado:")]
        public string CpfCnpjAutuado { get; set; }

        [Display(Name = "Nome Autuado:")]
        public string NomeAutuado { get; set; }

        [Display(Name = "Período:")]
        public DateTime? PeriodoInicial { get; set; }

        [Display(Name = "Período:")]
        public DateTime? PeriodoFinal { get; set; }

        public List<ResultadoConsultaProcessoAutoInfracaoAguardandoGeracaoDividaAtivaViewModel> Processos { get; set; } = new List<ResultadoConsultaProcessoAutoInfracaoAguardandoGeracaoDividaAtivaViewModel>();
    }
}