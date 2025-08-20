namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarDiariaDevolucaoValorItemViewModel
    {
        public int DiariaDevolucaoValorItemID { get; set; }
        public int DiariaDevolucaoValorID { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public string Observacao { get; set; }
        public string MotivoRejeicao { get; set; }
        public string JustificativaRejeicao { get; set; }
        public string ObservacaoRejeicao { get; set; }
        public ESituacaoDiariaDevolucaoValorItem SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}