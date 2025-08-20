namespace Repository.Logic.Modules.IAutenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    public interface IUsuarioRepository : IBaseRepositorio<Usuario>
    {
        void GravarLogAcesso(UsuarioHistoricoLogAcesso log);
    }
}
