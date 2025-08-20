namespace Repository.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art.Tos;
    using Architecture;
    using Context;
    using IArt;

    public class AtividadeArtRepository : RepositorioGenerico<AtividadeArt, CadastroContext>, IAtividadeArtRepository
    {
    }
}
