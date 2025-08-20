namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Application.ViewModel.Diaria.AlcadaAprovacao.Visualizar;
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarDiariaSolicitacaoAprovacaoViewModel
    {
        public int DiariaSolicitacaoAprovacaoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int DiariaAlcadaAprovacaoAprovadorID { get; set; }
        public ESituacaoDiariaSolicitacaoAprovacao SituacaoDecisaoValorID { get; set; }
        public int UsuarioDecisaoID { get; set; }
        public DateTime DataDecisao { get; set; }
        public int? DiariaMotivoRejeicaoID { get; set; }
        public string JustificativaRejeicaoCorrecao { get; set; }
        public VisualizarDiariaAlcadaAprovacaoAprovadorViewModel Aprovador { get; set; }
        public string UsuarioDecisao { get; set; }
        public string MotivoRejeicao { get; set; }
    }
}
