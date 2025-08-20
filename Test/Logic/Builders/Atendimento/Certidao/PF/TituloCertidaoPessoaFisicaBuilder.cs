using Domain.Logic.Entities.Atendimento.Certidao.PF;

namespace Test.Logic.Builders.Atendimento.Certidao.PF
{
    using System;

    internal class TituloCertidaoPessoaFisicaBuilder
    {
        private int _tituloCertidaoPessoaFisicaID;
        private int _certidaoPessoaFisicaID;
        private string _titulo;
        private string _atribuicao;
        private string _restricao;
        private DateTime _dataColacaoFormacao;
        private string _instituicaoCampus;
        private DateTime? _dataFim;
        private string _tipoTitulo;
        private CertidaoPessoaFisica _certidaoPessoaFisica;

        internal static TituloCertidaoPessoaFisicaBuilder CriarUmNovoTituloCertidaoPessoa()
        {
            return new TituloCertidaoPessoaFisicaBuilder();
        }

        internal TituloCertidaoPessoaFisicaBuilder ComTituloCertidaoPessoaFisicaID(int tituloCertidaoPessoaFisicaID)
        {
            _tituloCertidaoPessoaFisicaID = tituloCertidaoPessoaFisicaID;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComCertidaoPessoaFisicaID(int certidaoPessoaFisicaID)
        {
            _certidaoPessoaFisicaID = certidaoPessoaFisicaID;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComCertidaoPessoaFisica(CertidaoPessoaFisica certidaoPessoaFisica)
        {
            _certidaoPessoaFisica = certidaoPessoaFisica;
            _certidaoPessoaFisicaID = certidaoPessoaFisica.CertidaoPessoaFisicaID;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComTitulo(string titulo)
        {
            _titulo = titulo;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComAtribuicao(string atribuicao)
        {
            _atribuicao = atribuicao;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComRestricao(string restricao)
        {
            _restricao = restricao;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComDataColacaoFormacao(DateTime dataColacaoFormacao)
        {
            _dataColacaoFormacao = dataColacaoFormacao;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComInstituicaoCampus(string instituicaoCampus)
        {
            _instituicaoCampus = instituicaoCampus;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComDataFim(DateTime dataFim)
        {
            _dataFim = dataFim;
            return this;
        }

        internal TituloCertidaoPessoaFisicaBuilder ComTipoTitulo(string tipoTitulo)
        {
            _tipoTitulo = tipoTitulo;
            return this;
        }

        internal TituloCertidaoPessoaFisica Criar()
        {
            return new TituloCertidaoPessoaFisica
            {
                Atribuicao = _atribuicao,
                CertidaoPessoaFisica = _certidaoPessoaFisica,
                CertidaoPessoaFisicaID = _certidaoPessoaFisicaID,
                DataColacaoFormacao = _dataColacaoFormacao,
                DataFim = _dataFim,
                InstituicaoCampus = _instituicaoCampus,
                Restricao = _restricao,
                TipoTitulo = _tipoTitulo,
                Titulo = _titulo,
                TituloCertidaoPessoaFisicaID = _tituloCertidaoPessoaFisicaID
            };
        }
    }
}