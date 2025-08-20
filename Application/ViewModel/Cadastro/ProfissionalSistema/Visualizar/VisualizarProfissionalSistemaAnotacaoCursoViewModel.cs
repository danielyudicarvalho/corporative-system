namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;

    public class VisualizarProfissionalSistemaAnotacaoCursoViewModel
    {
        public int ProfissionalSistemaAnotacaoCursoID { get; set; }
        public string NomeCurso { get; set; }
        public string InstituicaoEnsino { get; set; }
        public ETipoAnotacaoCurso TipoValorID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataConclusao { get; set; }
        public ESituacaoProfissionalSistemaAnotacaoCurso SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}