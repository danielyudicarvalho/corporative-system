namespace Application.ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam.Manutencao
{
    using System;
    using Domain.Logic.ConstantTypes.Diaria;
    public class ResultadoConsultaDisponibilidadeOrcamDiariaViewModel
    {
        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string PessoaFisica { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
    }
}