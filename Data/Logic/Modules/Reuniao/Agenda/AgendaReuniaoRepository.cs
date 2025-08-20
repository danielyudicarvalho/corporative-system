namespace Data.Logic.Modules.Reuniao.Agenda
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using System;
    using System.Linq;

    public class AgendaReuniaoRepository : BaseRepositorio<AgendaReuniao, ECreaContext>, IAgendaReuniaoRepository
    {
        public bool ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(int agendaReuniaoID, DateTime dataInicio, DateTime dataFim, EFinalidadeReuniao finalidade, int? areaID)
        {
            return Existe(x => (x.DataHoraInicio <= dataInicio && x.DataHoraPrevisaoFim >= dataInicio || x.DataHoraInicio <= dataFim && x.DataHoraPrevisaoFim >= dataFim)
                                                              && x.FinalidadeValorID == finalidade
                                                              && x.AreaID == areaID
                                                              && x.SituacaoValorID != ESituacaoAgendaReuniao.CANCELADA
                               && x.AgendaReuniaoID != agendaReuniaoID);
        }

        public bool NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(int agendaReuniaoID, string numero, int exercicio, EFinalidadeReuniao finalidade, int? areaID, ETipoReuniao? tipo)
        {
            return Existe(x => x.Numero == numero &&
                               x.FinalidadeValorID == finalidade &&
                               x.Exercicio == exercicio
                               && x.AreaID == areaID
                               && x.TipoReuniaoValorID == tipo
                               && x.SituacaoValorID != ESituacaoAgendaReuniao.CANCELADA
                               && x.AgendaReuniaoID != agendaReuniaoID);
        }

        public IQueryable<AgendaReuniao> ObterAgendasValidasPorFinalidade(EFinalidadeReuniao finalidade)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAgendaReuniao.ATIVO && x.DataHoraInicio >= DateTime.Now && x.FinalidadeValorID == finalidade);
        }

        public IQueryable<AgendaReuniao> ObterUtilizadasEmSolicitacoes()
        {
            return ObterSomente(x => x.SolicitacoesDiarias.Any()).OrderByDescending(x => x.DataHoraInicio);
        }
    }
}