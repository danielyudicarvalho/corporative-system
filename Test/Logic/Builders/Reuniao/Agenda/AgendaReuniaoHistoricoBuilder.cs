namespace Test.Logic.Builders.Reuniao.Agenda
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Agenda;
    public class AgendaReuniaoHistoricoBuilder
    {
        private int agendaReuniaoHistoricoID;
        private int agendaReuniaoID;
        private ETipoReuniao? tipoReuniaoValorID;
        private string numero;
        private int? exercicio;
        private DateTime? dataHoraInicio;
        private DateTime? dataHoraPrevisaoFim;
        private ESituacaoAgendaReuniao? situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;

        public static AgendaReuniaoHistoricoBuilder CriarUmaNovoHistorico()
        {
            return new AgendaReuniaoHistoricoBuilder();
        }

        public AgendaReuniaoHistoricoBuilder ComAgendaReuniaoHistoricoID(int agendaReuniaoHistoricoID)
        {
            this.agendaReuniaoHistoricoID = agendaReuniaoHistoricoID;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComAgendaReuniaoID(int agendaReuniaoID)
        {
            this.agendaReuniaoID = agendaReuniaoID;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComTipoReuniaoValorID(ETipoReuniao tipoReuniaoValorID)
        {
            this.tipoReuniaoValorID = tipoReuniaoValorID;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComNumero(string numero)
        {
            this.numero = numero;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComExercicio(int exercicio)
        {
            this.exercicio = exercicio;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComDataHoraInicio(DateTime dataHoraInicio)
        {
            this.dataHoraInicio = dataHoraInicio;
            return this;
        }


        public AgendaReuniaoHistoricoBuilder ComDataHoraPrevisaoFim(DateTime dataHoraPrevisaoFim)
        {
            this.dataHoraPrevisaoFim = dataHoraPrevisaoFim;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComSituacaoValorID(ESituacaoAgendaReuniao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public AgendaReuniaoHistoricoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }


        public AgendaReuniaoHistorico Criar()
        {
            return new AgendaReuniaoHistorico
            {
                AgendaReuniaoHistoricoID = agendaReuniaoHistoricoID,
                AgendaReuniaoID = agendaReuniaoID,
                TipoReuniaoValorID = tipoReuniaoValorID,
                Numero = numero,
                Exercicio = exercicio,
                DataHoraInicio = dataHoraInicio,
                DataHoraPrevisaoFim = dataHoraPrevisaoFim,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro
            };
        }

    }
}
