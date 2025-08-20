namespace Application.ViewModel.Processo.Atendimento.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaProcessoAtendimentoViewModel
    {
        public int ProcessoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public string DescricaoServico { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoProcessoAtendimento SituacaoValorID { get; set; }
        public bool PodeArquivar { get; internal set; }
        public bool PodeDesarquivar { get; internal set; }
        public bool PodeDistribuir { get; internal set; }
        public bool PodeTransferir { get; internal set; }
        public bool PodeResponderRelatoPlenario { get; internal set; }
        public bool PodeInserirArea { get; internal set; }
        public bool PodeGerarAnuidade { get; internal set; }
        public bool PodeGerarCAT { get; internal set; }

        public List<ResultadoConsultaAreaResponsavelProcessoViewModel> AreasResponsaveisAtivas { get; set; } = new List<ResultadoConsultaAreaResponsavelProcessoViewModel>();
    }
}