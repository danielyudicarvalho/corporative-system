namespace Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta
{
    using Architecture;
    using Entities.Reuniao.Pauta;
    public interface IReuniaoPautaRepository : IBaseRepositorio<ReuniaoPauta>
    {
        bool ExisteAtivoPorAgendaReuniao(int agendaReuniaoID);
    }
}