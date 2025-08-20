namespace Test.Logic.Builders.Reuniao.Agenda
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using System;
    using System.Collections.Generic;

    internal class AgendaReuniaoBuilder
    {
        private int _agendaReuniaoID;
        private EFinalidadeReuniao _finalidadeValorID;
        private int? _areaID;
        private ETipoReuniao? _tipoReuniaoValorID;
        private string _numero;
        private int _exercicio;
        private DateTime _dataHoraInicio;
        private DateTime _dataHoraPrevisaoFim;
        private ESituacaoAgendaReuniao _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private Area _area;
        private readonly IList<AgendaReuniaoHistorico> _historicos = new List<AgendaReuniaoHistorico>();

        internal static AgendaReuniaoBuilder CriarUmaNovaAgendaReuniao()
        {
            return new AgendaReuniaoBuilder();
        }

        internal AgendaReuniaoBuilder ComAgendaReuniaoID(int agendaReuniaoID)
        {
            _agendaReuniaoID = agendaReuniaoID;
            return this;
        }

        internal AgendaReuniaoBuilder ComFinalidadeValorID(EFinalidadeReuniao finalidadeValorID)
        {
            _finalidadeValorID = finalidadeValorID;
            return this;
        }

        internal AgendaReuniaoBuilder ComTipoReuniaoValorID(ETipoReuniao tipoReuniaoValorID)
        {
            _tipoReuniaoValorID = tipoReuniaoValorID;
            return this;
        }

        internal AgendaReuniaoBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal AgendaReuniaoBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal AgendaReuniaoBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal AgendaReuniaoBuilder ComExercicio(int exercicio)
        {
            _exercicio = exercicio;
            return this;
        }

        internal AgendaReuniaoBuilder ComDataHoraInicio(DateTime dataHoraInicio)
        {
            _dataHoraInicio = dataHoraInicio;
            return this;
        }

        internal AgendaReuniaoBuilder ComDataHoraPrevisaoFim(DateTime dataHoraPrevisaoFim)
        {
            _dataHoraPrevisaoFim = dataHoraPrevisaoFim;
            return this;
        }

        internal AgendaReuniaoBuilder ComSituacaoValorID(ESituacaoAgendaReuniao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AgendaReuniaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal AgendaReuniaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal AgendaReuniaoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal AgendaReuniaoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal AgendaReuniaoBuilder AdicionarHistorico(AgendaReuniaoHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal AgendaReuniao Criar()
        {
            return new AgendaReuniao
            {
                AgendaReuniaoID = _agendaReuniaoID,
                FinalidadeValorID = _finalidadeValorID,
                AreaID = _areaID,
                Area = _area,
                TipoReuniaoValorID = _tipoReuniaoValorID,
                Numero = _numero,
                Exercicio = _exercicio,
                DataHoraInicio = _dataHoraInicio,
                DataHoraPrevisaoFim = _dataHoraPrevisaoFim,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                Historicos = _historicos
            };
        }
    }
}