namespace DataCore.Logic.Modules.BI.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.BI.Art;
    using Domain.Logic.Interfaces.Repository.Modules.BI.Art;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtGerencialRepository : BaseRepositorio<ArtGerencial, BIContext>, IArtGerencialRepository
    {
        public List<ArtGerencial> ObterArtsSincronizacaoMobile(int municipioID, ETipoArt tipoArt, int quantidadeMaximaRegistros, int? artID)
        {
            artID = artID ?? 0;

            return ObterSomentePaginando(x => x.TipoArtID == tipoArt && x.ArtID > artID, x => x.ArtID, 0, quantidadeMaximaRegistros).ToList();
        }
    }
}