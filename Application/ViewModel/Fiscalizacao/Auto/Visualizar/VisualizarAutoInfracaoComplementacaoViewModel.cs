namespace Application.ViewModel.Fiscalizacao.Auto.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarAutoInfracaoComplementacaoViewModel
    {
        public int AutoInfracaoComplementacaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public int? EmpresaPessoaID { get; set; }
        public int? ArtID { get; set; }
        public string Observacao { get; set; }
        public ESituacaoAIComplementacaoDefesaInstrucao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Art { get; set; }
        public  string Profissional { get; set; }
        public  string Empresa { get; set; }
        public  string UsuarioCadastro { get; set; }
        public  string UsuarioAtualizacao { get; set; }
    }
}
