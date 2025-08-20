namespace Application.ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao
{
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using Visualizar;

    public class ResultadoConsultaDiariaAprovacaoViewModel
    {
        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string PessoaFisica { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public int OrdemAprovadorAtual { get; set; }
        public string Cargo { get; set; }
        public DateTime DataConclusao { get; set; }
        public string Objetivo { get; set; }
        public string Justificativa { get; set; }

        public List<VisualizarDiariaSolicitacaoRoteiroViewModel> RoteirosAtivos { get; set; } = new List<VisualizarDiariaSolicitacaoRoteiroViewModel>();
    }
}