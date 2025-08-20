namespace Data.Logic.Modules.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;

    public class FinalidadeArtRepository : BaseRepositorio<FinalidadeArt, ECreaContext>, IFinalidadeArtRepository
    {
        public List<FinalidadeArt> ObterFinalidadesAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoFinalidadeArt.ATIVA).OrderBy(x => x.Descricao).ToList();
        }
    }
}