namespace Data.Logic.Modules.Art
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    public class NivelOperacaoArtRepository : BaseRepositorio<NivelOperacaoArt,ECreaContext>, INivelOperacaoArtRepository
    {
        public IQueryable<NivelOperacaoArt> ObterTodosAtivos()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoNivelOperacaoArt.ATIVO);
        }
    }
}
