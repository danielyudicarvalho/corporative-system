namespace Application.ViewModel.Diaria.Solicitacao.AguardandoPagamento.Manutencao
{
    using Domain.Logic.ConstantTypes.Diaria;
    using System;

    public class ResultadoConsultaDiariaAguardandoPagamentoViewModel
    {
        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string PessoaFisica { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public DateTime DataConclusao { get; set; }
        public DateTime DataPrimeiroTrecho { get; set; }
    }
}