namespace Application.ViewModel.Diaria.PrestacaoConta.Conferencia
{
    using System;
    using System.Collections.Generic;
    using Solicitacao.Visualizar;
    using Domain.Logic.ConstantTypes.Diaria;
    public class ResultadoConsultaConferirPrestacaoContaDiariaViewModel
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
        public bool Selecionada { get; set; }

        public VisualizarDiariaPrestacaoContaViewModel PrestacaoContaValida { get; set; }
        public List<VisualizarDiariaSolicitacaoRoteiroViewModel> RoteirosAtivos { get; set; } = new List<VisualizarDiariaSolicitacaoRoteiroViewModel>();

    }
}
