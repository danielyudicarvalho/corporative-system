namespace Application.ViewModel.Processo.AutoInfracao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class VisualizarProcessoAIJulgamentoInstrucaoTecnicaViewModel
    {
        public int ProcessoAIJulgamentoInstrucaoTecnicaID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int AnalistaTecnicoPessoaID { get; set; }
        public string AnalistaTecnico { get; set; }
        public string Fundamentacao { get; set; }
        public string SugestaoVoto { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public string TituloDocumento { get; set; }
        public string TextoDocumento { get; set; }
        public ESituacaoProcessoAIJulgamentoInstrucaoTecnica SituacaoValorID { get; set; }
        public ESituacaoPenalidadeComSituacaoRelato? SituacaoPenalidadeValorID { get; set; }
        public int? MotivoPenalidadeID { get; set; }
        public string MotivoPenalidade { get; set; }
        public string JustificativaPenalidade { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}