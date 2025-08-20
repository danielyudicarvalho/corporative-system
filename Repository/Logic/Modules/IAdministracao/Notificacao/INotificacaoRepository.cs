namespace Repository.Logic.Modules.IAdministracao.Notificacao
{
    using Domain.Logic.Interfaces.Repository.Architecture;

    public interface INotificacaoRepository : IBaseRepositorio<Domain.Logic.Entities.Administracao.Notificacao.Notificacao>
    {
        bool InserirNotificacao(Domain.Logic.Entities.Administracao.Notificacao.Notificacao entidade);
    }
}
