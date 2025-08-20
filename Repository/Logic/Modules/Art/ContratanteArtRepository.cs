namespace Repository.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using Architecture;
    using Context;
    using IArt;

    public class ContratanteArtRepository : RepositorioGenerico<ContratanteArt, CadastroContext>, IContratanteArtRepository
    {
    }
}
