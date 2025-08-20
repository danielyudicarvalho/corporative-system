namespace Test.Logic.Builders.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.GestaoPessoal;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System;

    internal class ColaboradorHistoricoBuilder
    {
        private int _colaboradorHistoricoID;
        private int _colaboradorID;
        private int _pessoaFisicaID;
        private int _matricula;
        private ETipoConselho? _tipoConselhoValorID;
        private string _numeroConselho;
        private bool _efetivo;
        private DateTime? _dataValidade;
        private ESituacaoColaborador _situacaoValorID;
        private Colaborador _colaborador;
        private PessoaFisica _pessoaFisica;

        internal static ColaboradorHistoricoBuilder CriarUmNovaColaboradorHistorico()
        {
            return new ColaboradorHistoricoBuilder();
        }

        internal ColaboradorHistoricoBuilder ComColaboradorHistoricoID(int colaboradorHistoricoID)
        {
            _colaboradorHistoricoID = colaboradorHistoricoID;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComColaboradorID(int colaboradorID)
        {
            _colaboradorID = colaboradorID;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComColaborador(Colaborador colaborador)
        {
            _colaborador = colaborador;
            _colaboradorID = colaborador.ColaboradorID;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComPessoaFisicaID(int pessoaFisicaID)
        {
            _pessoaFisicaID = pessoaFisicaID;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComPessoaFisica(PessoaFisica pessoaFisica)
        {
            _pessoaFisica = pessoaFisica;
            _pessoaFisicaID = pessoaFisica.PessoaID;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComMatricula(int matricula)
        {
            _matricula = matricula;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComTipoConselho(ETipoConselho tipoConselhoValorID)
        {
            _tipoConselhoValorID = tipoConselhoValorID;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComNumeroConselho(string numeroConselho)
        {
            _numeroConselho = numeroConselho;
            return this;
        }

        internal ColaboradorHistoricoBuilder SendoEfetivo()
        {
            _efetivo = true;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComDataValidade(DateTime dataValidade)
        {
            _dataValidade = dataValidade;
            return this;
        }

        internal ColaboradorHistoricoBuilder ComSituacao(ESituacaoColaborador situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ColaboradorHistorico Criar()
        {
            return new ColaboradorHistorico
            {
                ColaboradorID = _colaboradorID,
                DataValidade = _dataValidade,
                Efetivo = _efetivo,
                Matricula = _matricula,
                NumeroConselho = _numeroConselho,
                PessoaFisica = _pessoaFisica,
                PessoaFisicaID = _pessoaFisicaID,
                SituacaoValorID = _situacaoValorID,
                TipoConselhoValorID = _tipoConselhoValorID,
                Colaborador = _colaborador,
                ColaboradorHistoricoID = _colaboradorHistoricoID
            };
        }
    }
}