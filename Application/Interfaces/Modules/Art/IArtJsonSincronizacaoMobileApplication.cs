namespace Application.Interfaces.Modules.Art
{
    using Architecture;
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using System.Collections.Generic;

    public interface IArtJsonSincronizacaoMobileApplication : IBaseApplication<ArtJsonSincronizacaoMobile>
    {
        int ObterTotalArtsSincronizacaoMobile(int municipioID);
        List<ArtJsonSincronizacaoMobile> ObterArtsSincronizacaoMobile(int municipioID, int quantidadeMaximaRegistros, int artJsonSincronizacaoMobileID);
        int ObterTotalArtsMultiplaMensalSincronizacaoMobile();
        List<ArtJsonSincronizacaoMobile> ObterArtsMultiplaMensalSincronizacaoMobile(int quantidadeMaximaRegistros, int artJsonSincronizacaoMobileID);
        void InserirAtualizarArts(List<ArtJsonSincronizacaoMobile> arts);
        void CancelarJsonDeArtsNaoAtivas();
    }
}