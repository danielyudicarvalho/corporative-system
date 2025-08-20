namespace Core.Logic.Atendimento
{
    using Cadastro;
    using ConstantTypes;
    using System;
    using Autenticacao;

    public class TituloProcessoPessoaFisica
    {
        public int TituloProcessoPessoaFisicaID { get; set; }
        public int ProcessoID { get; set; }
        public string Restricao { get; set; }
        public string Atribuicao { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int? SolicitacaoItemRegistroID { get; set; }
        public DateTime? DataColacaoConclusao { get; set; }
        public DateTime? DataFim { get; set; }
        public int? InstituicaoCursoID { get; set; }
        public ETipoRegistroPessoaFisica? TipoRegistroPessoaFisicaValorID { get; set; }
        public ESituacaoTituloProcessoPessoaFisica SituacaoValorID { get; set; }
        public int? TituloProcessoPessoaFisicaAnteriorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoPessoaFisica ProcessoPessoaFisica { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual InstituicaoCurso InstituicaoCurso { get; set; }
        public virtual SolicitacaoItemRegistro SolicitacaoItemRegistro { get; set; }
        public virtual TituloProcessoPessoaFisica TituloProcessoPessoaFisicaAnterior { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}
