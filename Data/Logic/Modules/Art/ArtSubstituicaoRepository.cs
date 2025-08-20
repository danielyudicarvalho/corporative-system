namespace Data.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Architecture;
    using Context;

    public class ArtSubstituicaoRepository : BaseRepositorio<ArtSubstituicao, ECreaContext>, IArtSubstituicaoRepository
    {
    }
}