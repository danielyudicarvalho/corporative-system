using Application.Interfaces.Architecture;
using Domain.Logic.Entities.Art.Cub;

namespace Application.Interfaces.Modules.Art.Cub
{
    public interface IReferenciaCalculoCubApplication : IBaseApplication<ReferenciaCalculoCub>
    {
        ReferenciaCalculoCub ObterUltimaReferenciaAtiva();
    }
}
