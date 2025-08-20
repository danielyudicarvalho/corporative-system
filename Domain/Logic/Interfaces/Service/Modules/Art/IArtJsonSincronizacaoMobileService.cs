namespace Domain.Logic.Interfaces.Service.Modules.Art
{
    using Architecture;
    using Entities.Art.SincronizacaoMobile;
    using System.Collections.Generic;

    public interface IArtJsonSincronizacaoMobileService : IBaseService<ArtJsonSincronizacaoMobile>
    {
        void InserirAtualizarArts(List<ArtJsonSincronizacaoMobile> arts);
        void CancelarJsonDeArtsNaoAtivas();
    }
}