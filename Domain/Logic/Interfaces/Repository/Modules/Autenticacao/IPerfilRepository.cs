namespace Domain.Logic.Interfaces.Repository.Modules.Autenticacao
{
    using System.Linq;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    public interface IPerfilRepository : IBaseRepositorio<Perfil>
    {
        IQueryable<Perfil> ObterPerfisComPermissaoVisualizarNoticiaPorGrupoAcesso(int grupoAcessoID);
        IQueryable<Perfil> ObterAtivos();
    }
}
