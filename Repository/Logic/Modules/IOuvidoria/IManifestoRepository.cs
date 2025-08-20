namespace Repository.Logic.Modules.IOuvidoria
{
    using Domain.Logic.Entities.Ouvidoria;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IManifestoRepository : IBaseRepositorio<Manifesto>
    {
        IQueryable<Manifesto> ObterTodosPorInteressado(int pessoaID);
    }
}