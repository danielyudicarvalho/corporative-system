namespace Application.ViewModel.Diaria.AlcadaAprovacao.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;

    public class ResultadoConsultaDiariaAlcadaAprovacaoViewModel
    {
        public int DiariaAlcadaAprovacaoID { get; set; }
        public string Area { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public ESituacaoDiariaAlcadaAprovacao SituacaoValorID { get; set; }
    }
}