namespace Application.Logic.Art
{
    using Architecture;
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using Interfaces.Modules.Art;
    using System.Collections.Generic;

    public class ArtJsonSincronizacaoMobileApplication : BaseApplication<ArtJsonSincronizacaoMobile>, IArtJsonSincronizacaoMobileApplication
    {
        private readonly IArtJsonSincronizacaoMobileRepository _repository;
        private readonly IArtJsonSincronizacaoMobileService _service;

        public ArtJsonSincronizacaoMobileApplication(IArtJsonSincronizacaoMobileRepository repository, IArtJsonSincronizacaoMobileService service)
        {
            _repository = repository;
            _service = service;
        }

        public int ObterTotalArtsSincronizacaoMobile(int municipioID)
        {
            return _repository.ObterTotalArtsSincronizacaoMobile(municipioID);
        }

        public List<ArtJsonSincronizacaoMobile> ObterArtsSincronizacaoMobile(int municipioID, int quantidadeMaximaRegistros, int artJsonSincronizacaoMobileID)
        {
            return _repository.ObterArtsSincronizacaoMobile(municipioID, quantidadeMaximaRegistros, artJsonSincronizacaoMobileID);
        }

        public int ObterTotalArtsMultiplaMensalSincronizacaoMobile()
        {
            return _repository.ObterTotalArtsMultiplaMensalSincronizacaoMobile();
        }

        public List<ArtJsonSincronizacaoMobile> ObterArtsMultiplaMensalSincronizacaoMobile(int quantidadeMaximaRegistros, int artJsonSincronizacaoMobileID)
        {
            return _repository.ObterArtsMultiplaMensalSincronizacaoMobile(quantidadeMaximaRegistros, artJsonSincronizacaoMobileID);
        }

        public void InserirAtualizarArts(List<ArtJsonSincronizacaoMobile> arts)
        {
            _service.InserirAtualizarArts(arts);
        }

        public void CancelarJsonDeArtsNaoAtivas()
        {
            _service.CancelarJsonDeArtsNaoAtivas();
        }
    }
}