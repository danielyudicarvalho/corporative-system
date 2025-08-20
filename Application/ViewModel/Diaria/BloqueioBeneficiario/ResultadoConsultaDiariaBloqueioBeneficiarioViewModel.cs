namespace Application.ViewModel.Diaria.BloqueioBeneficiario
{
    using Domain.Logic.ConstantTypes.Diaria;
    using Solicitacao.Visualizar;
    using System;

    public class ResultadoConsultaDiariaBloqueioBeneficiarioViewModel
    {
        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string PessoaFisica { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public DateTime DataConclusao { get; set; }
        public string PrazoTranscorridoDevolucaoValor { get; protected set; }
        //public string PrazoTranscorridoPrestacaoConta { get; protected set; }

        public VisualizarDiariaDevolucaoValorViewModel DevolucaoValorValida { get; set; }
    }
}