namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administrativo.Documento;
    using Cadastro.ProfissionalSistema;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class ProcessoAIJulgamentoViewModel
    {
        public int ProcessoAIJulgamentoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public ENivelInstanciaProcesso NivelInstanciaValorID { get; set; }
        public DateTime DataEnvioInstancia { get; set; }
        public int? ProcessoAIJulgamentoRelatorID { get; set; }
        public int? RelatorProcessoID { get; set; }
        public DateTime? DataRecebimentoRelator { get; set; }
        public DateTime? DataConclusaoRelator { get; set; }
        public int? ExercicioSessao { get; set; }
        public int? NumeroSessao { get; set; }
        public ETipoSessao? TipoSessaoValorID { get; set; }
        public int? DecisaoSumarioAnexoID { get; set; }
        public DateTime? DataDecisaoInstancia { get; set; }
        public ESituacaoPenalidade SituacaoPenalidadeValorID { get; set; }
        public string NumeroAR { get; set; }
        public bool GeradoOficioManual { get; set; }
        public DateTime? DataEnvioAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public int? ProcessoAIJulgamentoAnteriorID { get; set; }
        public int? TituloID { get; set; }
        public ESituacaoProcessoAIJulgamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public ProcessoAIInstanciaJulgadoraViewModel ProcessoAIInstanciaJulgadora { get; set; }
        public ProcessoAIJulgamentoRelatorViewModel ProcessoAIJulgamentoRelator { get; set; }
        public ProfissionalSistemaViewModel RelatorProcesso { get; set; }
        public ProcessoAdmDocumentoViewModel ProcessoAdmDocumento { get; set; }
        public ProcessoAIJulgamentoViewModel ProcessoAIJulgamentoAnterior { get; set; }
    }
}