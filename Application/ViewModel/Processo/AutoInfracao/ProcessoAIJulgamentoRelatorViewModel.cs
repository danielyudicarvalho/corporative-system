namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administrativo.Documento;
    using Cadastro.ProfissionalSistema;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class ProcessoAIJulgamentoRelatorViewModel
    {
        public int ProcessoAIJulgamentoRelatorID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int RelatorPessoaID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public ProfissionalSistemaViewModel Relator { get; set; }
        public ProcessoAdmDocumentoViewModel Documento { get; set; }
    }
}