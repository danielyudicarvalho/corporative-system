namespace Test.Logic.Builders.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System;

    internal class CertidaoPessoaFisicaAnotacaoCursoBuilder
    {
        private int _certidaoPessoaFisicaAnotacaoCursoID;
        private int _certidaoPessoaFisicaID;
        private string _nomeCurso;
        private string _instituicaoEnsino;
        private string _tipo;
        private string _descricao;
        private DateTime _dataInicio;
        private DateTime _dataConclusao;
        private CertidaoPessoaFisica _certidaoPessoaFisica;

        internal static CertidaoPessoaFisicaAnotacaoCursoBuilder CriarUmaNovaAnotacaoCurso()
        {
            return new CertidaoPessoaFisicaAnotacaoCursoBuilder();
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComCertidaoPessoaFisicaAnotacaoCursoID(int certidaoPessoaFisicaAnotacaoCursoID)
        {
            _certidaoPessoaFisicaAnotacaoCursoID = certidaoPessoaFisicaAnotacaoCursoID;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComCertidaoPessoaFisicaID(int certidaoPessoaFisicaID)
        {
            _certidaoPessoaFisicaID = certidaoPessoaFisicaID;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComCertidaoPessoaFisica(CertidaoPessoaFisica certidaoPessoaFisica)
        {
            _certidaoPessoaFisica = certidaoPessoaFisica;
            _certidaoPessoaFisicaID = certidaoPessoaFisica.CertidaoPessoaFisicaID;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComNomeCurso(string nomeCurso)
        {
            _nomeCurso = nomeCurso;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComInstituicaoEnsino(string instituicaoEnsino)
        {
            _instituicaoEnsino = instituicaoEnsino;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComTipo(string tipo)
        {
            _tipo = tipo;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCursoBuilder ComDataConclusao(DateTime dataConclusao)
        {
            _dataConclusao = dataConclusao;
            return this;
        }

        internal CertidaoPessoaFisicaAnotacaoCurso Criar()
        {
            return new CertidaoPessoaFisicaAnotacaoCurso
            {
                CertidaoPessoaFisica = _certidaoPessoaFisica,
                CertidaoPessoaFisicaAnotacaoCursoID = _certidaoPessoaFisicaAnotacaoCursoID,
                CertidaoPessoaFisicaID = _certidaoPessoaFisicaID,
                DataConclusao = _dataConclusao,
                DataInicio = _dataInicio,
                Descricao = _descricao,
                InstituicaoEnsino = _instituicaoEnsino,
                NomeCurso = _nomeCurso,
                Tipo = _tipo
            };
        }
    }
}