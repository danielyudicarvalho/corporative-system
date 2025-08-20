namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarProfissionalTituloViewModel
    {
        public int ProfissionalTituloID { get; set; }
        public int PessoaID { get; set; }
        public int TituloProfissionalID { get; set; }
        public string DescricaoTitulo { get; set; }
        public DateTime DataColacaoConclusaoCurso { get; set; }
        public DateTime? DataFim { get; set; }
        public ESituacaoProfissionalTitulo SituacaoValorID { get; set; }
        public int? InstituicaoCursoID { get; set; }
        public string InstituicaoCursoInstituicaoCampusInstituicaoRazaoSocial { get; set; }
        public string InstituicaoCursoInstituicaoCampusNome { get; set; }
        public string InstituicaoCursoNome { get; set; }
        public int? ProfissionalTituloPaiID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Atribuicao { get; set; }
        public string Restricao { get; set; }
        public bool PossuiGeorreferenciamento { get; set; }
        public int? ExercicioCadastro { get; set; }
        public int? ProcessoID { get; set; }
    }
}