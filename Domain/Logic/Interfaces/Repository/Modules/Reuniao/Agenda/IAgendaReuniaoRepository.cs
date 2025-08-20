namespace Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda
{
    using Architecture;
    using ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using System;
    using System.Linq;

    public interface IAgendaReuniaoRepository : IBaseRepositorio<AgendaReuniao>
    {
        bool ExisteAgendaDiferenteDeCanceladaNoPeriodoPorFinalidadeEArea(int agendaReuniaoID, DateTime dataInicio, DateTime dataFim, EFinalidadeReuniao finalidade, int? areaID);
        bool NumeroJaUtilizadoPorNumeroExercicioFinalidadeArea(int agendaReuniaoID, string numero, int exercicio, EFinalidadeReuniao finalidade, int? areaID, ETipoReuniao? tipo);
        IQueryable<AgendaReuniao> ObterAgendasValidasPorFinalidade(EFinalidadeReuniao finalidade);
        IQueryable<AgendaReuniao> ObterUtilizadasEmSolicitacoes();
    }
}