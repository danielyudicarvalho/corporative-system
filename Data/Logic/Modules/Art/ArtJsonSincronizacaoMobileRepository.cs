namespace Data.Logic.Modules.Art
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtJsonSincronizacaoMobileRepository : BaseRepositorio<ArtJsonSincronizacaoMobile, ECreaJsonContext>, IArtJsonSincronizacaoMobileRepository
    {
        public int ObterTotalArtsSincronizacaoMobile(int municipioID)
        {
            return ContarSomente(x => x.SituacaoValorID == ESituacaoArtJsonSincronizacaoMobile.ATIVA && x.MunicipioID == municipioID && x.TipoArtValorID != ETipoArt.MULTIPLA_MENSAL);
        }

        public List<ArtJsonSincronizacaoMobile> ObterArtsSincronizacaoMobile(int municipioID, int quantidadeMaximaRegistros, int artJsonSincronizacaoMobileID)
        {
            return ObterSomentePaginando(x => x.ArtJsonSincronizacaoMobileID > artJsonSincronizacaoMobileID && x.SituacaoValorID == ESituacaoArtJsonSincronizacaoMobile.ATIVA && x.MunicipioID == municipioID && x.TipoArtValorID != ETipoArt.MULTIPLA_MENSAL, x => x.ArtJsonSincronizacaoMobileID, 0, quantidadeMaximaRegistros).ToList();
        }

        public int ObterTotalArtsMultiplaMensalSincronizacaoMobile()
        {
            return ContarSomente(x => x.SituacaoValorID == ESituacaoArtJsonSincronizacaoMobile.ATIVA && x.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL);
        }

        public List<ArtJsonSincronizacaoMobile> ObterArtsMultiplaMensalSincronizacaoMobile(int quantidadeMaximaRegistros, int artJsonSincronizacaoMobileID)
        {
            return ObterSomentePaginando(x => x.ArtJsonSincronizacaoMobileID > artJsonSincronizacaoMobileID && x.SituacaoValorID == ESituacaoArtJsonSincronizacaoMobile.ATIVA && x.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL, x => x.ArtJsonSincronizacaoMobileID, 0, quantidadeMaximaRegistros).ToList();
        }

        public List<ArtJsonSincronizacaoMobile> ObterArtsParaCancelarJson()
        {
            try
            {
                return context.ArtJsonSincronizacaoMobile.SqlQuery($@"SELECT json.* FROM dbo.ArtJsonSincronizacaoMobile json 
	                JOIN eCreaPRD.dbo.Art art ON art.ArtID = json.ArtID
                WHERE art.SituacaoValorID <> 21 AND json.SituacaoValorID = 21").ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<ArtJsonSincronizacaoMobile>();
            }
        }
    }
}