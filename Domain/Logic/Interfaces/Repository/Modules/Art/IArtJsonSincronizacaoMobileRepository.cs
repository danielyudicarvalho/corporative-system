namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Architecture;
    using Entities.Art.SincronizacaoMobile;
    using System.Collections.Generic;

    public interface IArtJsonSincronizacaoMobileRepository : IBaseRepositorio<ArtJsonSincronizacaoMobile>
    {
        int ObterTotalArtsSincronizacaoMobile(int municipioID);
        List<ArtJsonSincronizacaoMobile> ObterArtsSincronizacaoMobile(int municipioID, int quantidadeMaximaRegistros, int artGerencialJsonID);
        List<ArtJsonSincronizacaoMobile> ObterArtsMultiplaMensalSincronizacaoMobile(int quantidadeMaximaRegistros, int artJsonSincronizacaoMobileID);
        List<ArtJsonSincronizacaoMobile> ObterArtsParaCancelarJson();
        int ObterTotalArtsMultiplaMensalSincronizacaoMobile();
    }
}