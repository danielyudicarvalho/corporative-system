namespace Test.Logic.Builders.Cadastro.RenovacaoTerco
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System;
    using System.Collections.Generic;

    internal class CalendarioRenovacaoTercoBuilder
    {
        private int _calendarioRenovacaoTercoID;
        private DateTime _dataInicio;
        private DateTime _dataFim;
        private ETipoRenovacaoTerco _tipoOpcaoValorID;
        private ESituacaoCalendarioRenovacaoTerco _situacaoValorID;
        private int _exercicioQuitacaoAnuidade;
        private DateTime _dataLimiteQuitacaoAnuidade;
        private DateTime? _dataInicioMandato;
        private DateTime? _dataFimMandato;
        private readonly List<OpcaoProfissionalRenovacaoTerco> _opcoes = new List<OpcaoProfissionalRenovacaoTerco>();
        private readonly List<ProfissionalTituloRenovacaoTerco> _titulos = new List<ProfissionalTituloRenovacaoTerco>();

        internal static CalendarioRenovacaoTercoBuilder CriarUmNovoCalendario()
        {
            return new CalendarioRenovacaoTercoBuilder();
        }

        internal CalendarioRenovacaoTercoBuilder ComCalendarioRenovacaoTercoID(int calendarioRenovacaoTercoID)
        {
            _calendarioRenovacaoTercoID = calendarioRenovacaoTercoID;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComDataFim(DateTime dataFim)
        {
            _dataFim = dataFim;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComTipoOpcao(ETipoRenovacaoTerco tipoOpcaoValorID)
        {
            _tipoOpcaoValorID = tipoOpcaoValorID;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComSituacao(ESituacaoCalendarioRenovacaoTerco situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComExercicioQuitacaoAnuidade(int exercicioQuitacaoAnuidade)
        {
            _exercicioQuitacaoAnuidade = exercicioQuitacaoAnuidade;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComDataLimiteQuitacaoAnuidade(DateTime dataLimiteQuitacaoAnuidade)
        {
            _dataLimiteQuitacaoAnuidade = dataLimiteQuitacaoAnuidade;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComDataInicioMandato(DateTime dataInicioMandato)
        {
            _dataInicioMandato = dataInicioMandato;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder ComDataFimMandato(DateTime dataFimMandato)
        {
            _dataFimMandato = dataFimMandato;
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder AdicionarOpcao(OpcaoProfissionalRenovacaoTerco opcao)
        {
            _opcoes.Add(opcao);
            return this;
        }

        internal CalendarioRenovacaoTercoBuilder AdicionarTitulo(ProfissionalTituloRenovacaoTerco titulo)
        {
            _titulos.Add(titulo);
            return this;
        }

        internal CalendarioRenovacaoTerco Criar()
        {
            return new CalendarioRenovacaoTerco
            {
                CalendarioRenovacaoTercoID = _calendarioRenovacaoTercoID,
                DataFim = _dataFim,
                DataInicio = _dataInicio,
                OpcoesProfissionalRenovacaoTerco = _opcoes,
                Titulos = _titulos,
                SituacaoValorID = _situacaoValorID,
                TipoOpcaoValorID = _tipoOpcaoValorID,
                DataFimMandato = _dataFimMandato,
                DataInicioMandato = _dataInicioMandato,
                DataLimiteQuitacaoAnuidade = _dataLimiteQuitacaoAnuidade,
                ExercicioQuitacaoAnuidade = _exercicioQuitacaoAnuidade
            };
        }
    }
}