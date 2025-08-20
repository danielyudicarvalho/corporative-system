using Application.Architecture;
using Application.Interfaces.Modules.Art.Cub;
using Domain.Logic.Entities.Art.Cub;
using Domain.Logic.Interfaces.Repository.Modules.Art.Cub;

namespace Application.Logic.Art.Cub
{
    public class ReferenciaCalculoCubApplication : BaseApplication<ReferenciaCalculoCub>, IReferenciaCalculoCubApplication
    {
        private readonly IReferenciaCalculoCubRepository repository;

        public ReferenciaCalculoCubApplication(IReferenciaCalculoCubRepository repository)
        {
            this.repository = repository;
        }
        public ReferenciaCalculoCub ObterUltimaReferenciaAtiva()
        {
            return repository.ObterUltimaReferenciaAtiva();
        }
    }
}
