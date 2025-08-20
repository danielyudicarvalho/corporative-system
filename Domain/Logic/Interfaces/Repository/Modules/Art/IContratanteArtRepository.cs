namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Architecture;
    using Entities.Art;

    public interface IContratanteArtRepository : IBaseRepositorio<ContratanteArt>
    {
        ContratanteArt ObterPorArtID(int artID);
    }
}