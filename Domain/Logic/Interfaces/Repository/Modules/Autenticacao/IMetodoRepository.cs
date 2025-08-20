namespace Domain.Logic.Interfaces.Repository.Modules.Autenticacao
{
    using System.Linq;
    using Architecture;
    using Entities.Autenticacao;
    public interface IMetodoRepository : IBaseRepositorio<Metodo>
    {
        IQueryable<Metodo> ObterPorPerfilID(int perfilID);
    }
}