namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Agenda
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using Architecture;
    public interface IAgendaReuniaoService : IBaseService<AgendaReuniao>
    {
        AgendaReuniao Inserir(AgendaReuniao agendaReuniao, UsuarioLogado usuarioLogado);

        AgendaReuniao Editar(AgendaReuniao agendaReuniao, UsuarioLogado usuarioLogado);

        AgendaReuniao Cancelar(int id, UsuarioLogado usuarioLogado);

        AgendaReuniao ObterPorID(int id);
    }
}
