namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;

    internal class ProfissionalSistemaAnotacaoCursoBuilder
    {
        private int _profissionalSistemaAnotacaoCursoID;
        private int _profissionalSistemaID;
        private string _nomeCurso;
        private string _instituicaoEnsino;
        private ETipoAnotacaoCurso _tipoValorID;
        private string _descricao;
        private DateTime _dataInicio;
        private DateTime _dataConclusao;
        private ESituacaoProfissionalSistemaAnotacaoCurso _situacaoValorID;
        private ProfissionalSistema _profissionalSistema;

        internal static ProfissionalSistemaAnotacaoCursoBuilder CriarUmNovoProfissionalSistemaAnotacaoCurso()
        {
            return new ProfissionalSistemaAnotacaoCursoBuilder();
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComProfissionalSistemaAnotacaoCursoID(int profissionalSistemaAnotacaoCursoID)
        {
            _profissionalSistemaAnotacaoCursoID = profissionalSistemaAnotacaoCursoID;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalSistemaID = profissionalSistema.PessoaID;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComNomeCurso(string nomeCurso)
        {
            _nomeCurso = nomeCurso;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComInstituicaoEnsino(string instituicaoEnsino)
        {
            _instituicaoEnsino = instituicaoEnsino;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComTipoAnotacaoCurso(ETipoAnotacaoCurso tipoValorID)
        {
            _tipoValorID = tipoValorID;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComDataConclusao(DateTime dataConclusao)
        {
            _dataConclusao = dataConclusao;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCursoBuilder ComSituacao(ESituacaoProfissionalSistemaAnotacaoCurso situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProfissionalSistemaAnotacaoCurso Criar()
        {
            return new ProfissionalSistemaAnotacaoCurso
            {
                ProfissionalSistemaID = _profissionalSistemaID,
                SituacaoValorID = _situacaoValorID,
                DataInicio = _dataInicio,
                NomeCurso = _nomeCurso,
                InstituicaoEnsino = _instituicaoEnsino,
                Descricao = _descricao,
                ProfissionalSistema = _profissionalSistema,
                ProfissionalSistemaAnotacaoCursoID = _profissionalSistemaAnotacaoCursoID,
                TipoValorID = _tipoValorID,
                DataConclusao = _dataConclusao
            };
        }
    }
}