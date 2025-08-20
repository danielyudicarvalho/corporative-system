namespace Domain.Logic.Entities.Reuniao.Agenda
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using static System.DateTime;
    public class AgendaReuniaoHistorico : BaseEntity
    {
        public AgendaReuniaoHistorico() { }
        internal AgendaReuniaoHistorico(AgendaReuniao agendaReuniao)
        {
            TipoReuniaoValorID = agendaReuniao.TipoReuniaoValorID;
            Numero = agendaReuniao.Numero;
            Exercicio = agendaReuniao.Exercicio;
            DataHoraInicio = agendaReuniao.DataHoraInicio;
            DataHoraPrevisaoFim = agendaReuniao.DataHoraPrevisaoFim;
            SituacaoValorID = agendaReuniao.SituacaoValorID;

            InformarUsuarioDataCadastro(agendaReuniao.UsuarioCadastroID);
        }
        internal AgendaReuniaoHistorico(AgendaReuniao atual, AgendaReuniao novo, int usuarioID)
        {

            if (atual.TipoReuniaoValorID != novo.TipoReuniaoValorID)
                TipoReuniaoValorID = novo.TipoReuniaoValorID;

            if (atual.Numero != novo.Numero)
                Numero = novo.Numero;

            if (atual.Exercicio != novo.Exercicio)
                Exercicio = novo.Exercicio;

            if (atual.DataHoraInicio != novo.DataHoraInicio)
                DataHoraInicio = novo.DataHoraInicio;

            if (atual.DataHoraPrevisaoFim != novo.DataHoraPrevisaoFim)
                DataHoraPrevisaoFim = novo.DataHoraPrevisaoFim;

            InformarUsuarioDataCadastro(usuarioID);

        }
        internal AgendaReuniaoHistorico(ESituacaoAgendaReuniao situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            InformarUsuarioDataCadastro(usuarioID);
        }
        public int AgendaReuniaoHistoricoID { get; set; }
        public int AgendaReuniaoID { get; set; }
        public ETipoReuniao? TipoReuniaoValorID { get; set; }
        public string Numero { get; set; }
        public int? Exercicio { get; set; }
        public DateTime? DataHoraInicio { get; set; }
        public DateTime? DataHoraPrevisaoFim { get; set; }
        public ESituacaoAgendaReuniao? SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual AgendaReuniao AgendaReuniao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }
        private void InformarUsuarioDataCadastro(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}
