namespace Application.Logic.Art.ArtSubstituicao
{
    using System.Collections.Generic;
    using Architecture;
    using Interfaces.Modules.Art.ArtSubstituicao;
    using ViewModel.Art.ArtSubstituicao;
    using global::AutoMapper;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;

    public class ArtMotivoIndeferimentoSubstituicaoApplication : BaseApplication<ArtMotivoIndeferimentoSubstituicao>, IArtMotivoIndeferimentoSubstituicaoApplication
    {
        private readonly IArtMotivoIndeferimentoSubstituicaoRepository _repository;

        public ArtMotivoIndeferimentoSubstituicaoApplication(IArtMotivoIndeferimentoSubstituicaoRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<ArtMotivoIndeferimentoSubstituicaoViewModel> ObterMotivosAtivos()
        {
            return Mapper.Map<IEnumerable<ArtMotivoIndeferimentoSubstituicaoViewModel>>(_repository.ObterMotivosAtivos());
        }
    }
}