namespace Data.Logic.Modules.Manifesto
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Ouvidoria;
    using Domain.Logic.Interfaces.Repository.Modules.Manifesto;

    public class ManifestoRepository : BaseRepositorio<Manifesto, ECreaContext>, IManifestoRepository
    {
    }
}