namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using System.Linq;
    using Domain.Logic.Entities.Art;
    using Architecture;
    public interface INivelOperacaoArtRepository : IBaseRepositorio<NivelOperacaoArt>
    {
        IQueryable<NivelOperacaoArt> ObterTodosAtivos();
    }
}
