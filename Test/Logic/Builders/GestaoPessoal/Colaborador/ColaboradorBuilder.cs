namespace Test.Logic.Builders.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.GestaoPessoal;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using System;
    using System.Collections.Generic;

    internal class ColaboradorBuilder
    {
        private int _colaboradorID;
        private int _pessoaFisicaID;
        private int? _matricula;
        private ETipoConselho? _tipoConselhoValorID;
        private string _numeroConselho;
        private int? _colaboradorEnquadramentoFuncionalID;
        private bool _efetivo;
        private DateTime? _dataValidade;
        private ESituacaoColaborador _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private PessoaFisica _pessoaFisica;
        private ColaboradorEnquadramentoFuncional _enquadramentoFuncional;
        private readonly List<ColaboradorEnquadramentoFuncional> _enquadramentos = new List<ColaboradorEnquadramentoFuncional>();
        private readonly List<ColaboradorHistorico> _historicos = new List<ColaboradorHistorico>();
        private readonly IList<ColaboradorAfastamento> afastamentos = new List<ColaboradorAfastamento>();
        private readonly IList<ColaboradorAcessoForaExpediente> acessos = new List<ColaboradorAcessoForaExpediente>();

        internal static ColaboradorBuilder CriarUmNovoColaborador()
        {
            return new ColaboradorBuilder();
        }

        internal ColaboradorBuilder ComColaboradorID(int colaboradorID)
        {
            _colaboradorID = colaboradorID;
            return this;
        }

        internal ColaboradorBuilder ComPessoaFisicaID(int pessoaFisicaID)
        {
            _pessoaFisicaID = pessoaFisicaID;
            return this;
        }

        internal ColaboradorBuilder ComPessoaFisica(PessoaFisica pessoaFisica)
        {
            _pessoaFisica = pessoaFisica;
            _pessoaFisicaID = pessoaFisica.PessoaID;
            return this;
        }

        internal ColaboradorBuilder ComMatricula(int matricula)
        {
            _matricula = matricula;
            return this;
        }

        internal ColaboradorBuilder ComTipoConselho(ETipoConselho tipoConselhoValorID)
        {
            _tipoConselhoValorID = tipoConselhoValorID;
            return this;
        }

        internal ColaboradorBuilder ComNumeroConselho(string numeroConselho)
        {
            _numeroConselho = numeroConselho;
            return this;
        }

        internal ColaboradorBuilder ComColaboradorEnquadramentoFuncionalID(int enquadramentoFuncionalID)
        {
            _colaboradorEnquadramentoFuncionalID = enquadramentoFuncionalID;
            return this;
        }

        internal ColaboradorBuilder ComEnquadramentoFuncional(ColaboradorEnquadramentoFuncional enquadramentoFuncional)
        {
            _enquadramentoFuncional = enquadramentoFuncional;
            _colaboradorEnquadramentoFuncionalID = enquadramentoFuncional.ColaboradorEnquadramentoFuncionalID;
            return this;
        }

        internal ColaboradorBuilder SendoEfetivo()
        {
            _efetivo = true;
            return this;
        }

        internal ColaboradorBuilder ComDataValidade(DateTime dataValidade)
        {
            _dataValidade = dataValidade;
            return this;
        }

        internal ColaboradorBuilder ComSituacao(ESituacaoColaborador situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ColaboradorBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ColaboradorBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }
        internal ColaboradorBuilder AdicionarEnquadramentoFuncional(ColaboradorEnquadramentoFuncional enquadramentoFuncional)
        {
            _enquadramentos.Add(enquadramentoFuncional);
            return this;
        }

        internal ColaboradorBuilder AdicionarHistorico(ColaboradorHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal ColaboradorBuilder AdicionarAfastamento(ColaboradorAfastamento afastamento)
        {
            afastamentos.Add(afastamento);
            return this;
        }

        internal ColaboradorBuilder AdicionarAcessoForaExpediente(ColaboradorAcessoForaExpediente acesso)
        {
            acessos.Add(acesso);
            return this;
        }

        internal Colaborador Criar()
        {
            return new Colaborador
            {
                ColaboradorID = _colaboradorID,
                DataValidade = _dataValidade,
                Efetivo = _efetivo,
                EnquadramentoFuncional = _enquadramentoFuncional,
                ColaboradorEnquadramentoFuncionalID = _colaboradorEnquadramentoFuncionalID,
                Enquadramentos = _enquadramentos,
                Historicos = _historicos,
                Matricula = _matricula,
                NumeroConselho = _numeroConselho,
                PessoaFisica = _pessoaFisica,
                PessoaFisicaID = _pessoaFisicaID,
                SituacaoValorID = _situacaoValorID,
                TipoConselhoValorID = _tipoConselhoValorID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                Afastamentos = afastamentos,
                AcessosForaExpediente = acessos
            };
        }
    }
}