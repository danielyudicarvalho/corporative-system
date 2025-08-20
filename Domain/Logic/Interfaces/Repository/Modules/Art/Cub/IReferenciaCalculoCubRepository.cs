using Domain.Logic.Entities.Art.Cub;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Art.Cub
{
    public interface IReferenciaCalculoCubRepository : IBaseRepositorio<ReferenciaCalculoCub>
    {
        ReferenciaCalculoCub ObterUltimaReferenciaAtiva();
    }
}
