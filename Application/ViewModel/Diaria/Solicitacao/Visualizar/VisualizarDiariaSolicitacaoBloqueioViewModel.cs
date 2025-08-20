namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;

    public class VisualizarDiariaSolicitacaoBloqueioViewModel
    {
        public int DiariaSolicitacaoBloqueioID { get; set; }
        public EMotivoBloqueioSolicitacaoDiaria MotivoBloqueioValorID { get; set; }
        public ESituacaoDiariaSolicitacaoBloqueio SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}