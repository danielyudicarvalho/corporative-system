namespace Test.Logic.Builders.Cadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System;
    using System.Collections.Generic;

    internal class ProfissionalTituloRenovacaoTercoBuilder
    {
        private int _profissionalTituloRenovacaoTercoID;
        private int _profissionalSistemaID;
        private int _tituloProfissionalID;
        private int _exercicio;
        private DateTime _dataPagamentoAnuidade;
        private ProfissionalSistema _profissionalSistema;
        private TituloProfissional _tituloProfissional;
        private readonly List<OpcaoProfissionalRenovacaoTerco> _opcoes = new List<OpcaoProfissionalRenovacaoTerco>();

        internal static ProfissionalTituloRenovacaoTercoBuilder CriarUmNovoTitulo()
        {
            return new ProfissionalTituloRenovacaoTercoBuilder();
        }

        internal ProfissionalTituloRenovacaoTercoBuilder ComProfissionalTituloRenovacaoTercoID(int profissionalTituloRenovacaoTercoID)
        {
            _profissionalTituloRenovacaoTercoID = profissionalTituloRenovacaoTercoID;
            return this;
        }

        internal ProfissionalTituloRenovacaoTercoBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal ProfissionalTituloRenovacaoTercoBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalSistemaID = profissionalSistema.PessoaID;
            return this;
        }

        internal ProfissionalTituloRenovacaoTercoBuilder ComTituloProfissionalID(int tituloProfissionalID)
        {
            _tituloProfissionalID = tituloProfissionalID;
            return this;
        }

        internal ProfissionalTituloRenovacaoTercoBuilder ComTituloProfissional(TituloProfissional tituloProfissional)
        {
            _tituloProfissional = tituloProfissional;
            _tituloProfissionalID = tituloProfissional.TituloProfissionalID;
            return this;
        }

        internal ProfissionalTituloRenovacaoTercoBuilder ComExercicio(int exercicio)
        {
            _exercicio = exercicio;
            return this;
        }

        internal ProfissionalTituloRenovacaoTercoBuilder ComDataPagamentoAnuidade(DateTime dataPagamentoAnuidade)
        {
            _dataPagamentoAnuidade = dataPagamentoAnuidade;
            return this;
        }

        internal ProfissionalTituloRenovacaoTercoBuilder AdicionarOpcao(OpcaoProfissionalRenovacaoTerco opcao)
        {
            _opcoes.Add(opcao);
            return this;
        }

        internal ProfissionalTituloRenovacaoTerco Criar()
        {
            return new ProfissionalTituloRenovacaoTerco
            {
                DataPagamentoAnuidade = _dataPagamentoAnuidade,
                Exercicio = _exercicio,
                Opcoes = _opcoes,
                ProfissionalSistema = _profissionalSistema,
                ProfissionalSistemaID = _profissionalSistemaID,
                ProfissionalTituloRenovacaoTercoID = _profissionalTituloRenovacaoTercoID,
                TituloProfissional = _tituloProfissional,
                TituloProfissionalID = _tituloProfissionalID
            };
        }
    }
}