using Domain.Logic.Entities.Administracao.Notificacao;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAdministracao.Notificacao;

namespace Repository.Logic.Modules.Administracao.Notificacao
{
    public class NotificacaoLidaRepository : RepositorioGenerico<NotificacaoLida, AdministracaoContext>, INotificacaoLidaRepository
    {
    }
}
