namespace Domain.Logic.Services.Art
{
    using Architecture;
    using Entities.Art;
    using Interfaces.Service.Modules.Art;
    using Interfaces.Repository.Modules.Art;

    public class ArtMotivoIndeferimentoSubstituicaoService : BaseService<ArtMotivoIndeferimentoSubstituicao>, IArtMotivoIndeferimentoSubstituicaoService
    {
        private new readonly IArtMotivoIndeferimentoSubstituicaoRepository _repository;

        public ArtMotivoIndeferimentoSubstituicaoService(IArtMotivoIndeferimentoSubstituicaoRepository repository) : base(repository)
        {
            _repository = repository;
        }
    }
}