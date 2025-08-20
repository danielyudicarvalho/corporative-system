namespace Domain.Logic.Entities.Atendimento
{
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class TituloProcessoPessoaFisica
    {
        public TituloProcessoPessoaFisica() { }

        public TituloProcessoPessoaFisica(SolicitacaoItemRegistro item, int usuarioID)
        {
            TituloProfissionalID = item.TituloProfissionalID;
            DataColacaoConclusao = item.DataColacaoConclusao.Year > 1900 ? item.DataColacaoConclusao : (DateTime?)null;
            SolicitacaoItemRegistroID = item.SolicitacaoItemRegistroID;
            Atribuicao = item.Atribuicao;
            Restricao = item.Restricao;
            DataFim = item.DataFim;
            TipoRegistroPessoaFisicaValorID = !item.DataFim.HasValue ? (ETipoRegistroPessoaFisica?)null : ETipoRegistroPessoaFisica.Provisório;

            DataCadastro = Now;
            SituacaoValorID = ESituacaoTituloProcessoPessoaFisica.ATIVO;
            UsuarioCadastroID = usuarioID;
        }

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
        public EModalidadeEnsino? ModalidadeEnsinoValorID { get; set; }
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