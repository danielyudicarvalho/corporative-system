namespace Data.Logic.Modules.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;

    public class ContratanteArtRepository : BaseRepositorio<ContratanteArt, ECreaContext>, IContratanteArtRepository
    {
        public ContratanteArt ObterPorArtID(int artID)
        {
            return ObterUltimo(x => x.ArtID == artID);
        }
    }
}