namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;

    public class NotificacaoRepository : BaseRepositorio<Notificacao, ECreaContext>, INotificacaoRepository
    {
    }
}