namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class VisualizarProcessoAIJulgamentoRelatorViewModel
    {
        public int ProcessoAIJulgamentoRelatorID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int RelatorPessoaID { get; set; }
        public string Texto { get; set; }
        public ETipoTextoRelatoProcessoAutoInfracao? TipoTextoValorID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public string MotivoPenalidade { get; set; }
        public string Justificativa { get; set; }
        public ESituacaoProcessoAIJulgamentoRelator? SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string JustificativaAlterarSituacao { get; set; }
        public int? ProcessoMotivoAlterarSituacaoID { get; set; }
        public string MotivoAlterarSituacao { get; set; }
        public string UsuarioAlterarSituacao { get; set; }
        public string Fundamentacao { get; set; }
        public string Voto { get; set; }
        public DateTime? DataConclusao { get; set; }
    }
}