namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class VisualizarProcessoAIHistoricoViewModel
    {
        public VisualizarProcessoAIHistoricoViewModel()
        {
            ExibirNomeUsuarioAcaoBotoesVisualizar = true;
        }

        public bool ExibirNomeUsuarioAcaoBotoesVisualizar { get; set; }
        public EAcaoProcessoAutoInfracao AcaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? ProcessoAIJulgamentoID { get; set; }
        public ENivelInstanciaProcesso? ProcessoAIJulgamentoNivelInstanciaValorID { get; set; }
        public string ProcessoAIInstanciaJulgadoraDescricao { get; set; }
        public ESituacaoProcessoAutoInfracao? SituacaoValorID { get; set; }
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public bool AcaoPodeSerDetalhada { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Justificativa { get; set; }
        public string ProcessoMotivoDescricao { get; set; }
        public string Relator { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public string ProcessoMotivoModalidadeDescricao { get; set; }
        public string JustificativaModalidade { get; set; }
    }
}