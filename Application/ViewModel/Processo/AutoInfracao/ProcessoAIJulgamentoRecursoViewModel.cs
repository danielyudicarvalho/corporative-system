namespace Application.ViewModel.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Fiscalizacao.DefesaRecurso;
    using System;
    using System.Collections.Generic;

    public class ProcessoAIRecursoViewModel
    {
        public int ProcessoAIRecursoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public string DescricaoInstanciaJulgadora { get; set; }
        public ETipoInstanciaJulgadora TipoInstanciaJulgadoraValorID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int DefesaRecursoID { get; set; }
        public ESituacaoProcessoAIRecurso SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public DefesaRecursoViewModel DefesaRecurso { get; set; }

        public List<ProcessoAIRecursoDocumentoViewModel> Documentos { get; set; } = new List<ProcessoAIRecursoDocumentoViewModel>();
    }
}