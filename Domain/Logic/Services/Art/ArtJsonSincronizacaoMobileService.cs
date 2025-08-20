namespace Domain.Logic.Services.Art
{
    using Architecture;
    using ConstantTypes;
    using Entities.Art.SincronizacaoMobile;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Service.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtJsonSincronizacaoMobileService : BaseService<ArtJsonSincronizacaoMobile>, IArtJsonSincronizacaoMobileService
    {
        private new readonly IArtJsonSincronizacaoMobileRepository _repository;

        public ArtJsonSincronizacaoMobileService(IArtJsonSincronizacaoMobileRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public void CancelarJsonDeArtsNaoAtivas()
        {
            var arts = _repository.ObterArtsParaCancelarJson();
            if (!arts.Any()) return;

            arts.ForEach(a => a.Cancelar());

            _repository.AtualizarTodos(arts);
        }

        public void InserirAtualizarArts(List<ArtJsonSincronizacaoMobile> arts)
        {
            if (arts.All(a => !_repository.Existe(x => x.ArtID == a.ArtID)))
            {
                _repository.Inserir(arts);
                return;
            }

            arts.ForEach(art =>
            {
                var artJson = _repository.ObterUltimo(x => x.ArtID == art.ArtID && x.SituacaoValorID == ESituacaoArtJsonSincronizacaoMobile.ATIVA);
                if (artJson != null)
                {
                    if (artJson.Json == art.Json)
                    {
                        artJson.DataAtualizacao = art.DataAtualizacao;
                        _repository.Atualizar(artJson);
                        return;
                    }

                    artJson.Cancelar();
                    _repository.Atualizar(artJson);

                    _repository.Inserir(art);
                    return;
                }

                _repository.Inserir(art);
            });
        }
    }
}