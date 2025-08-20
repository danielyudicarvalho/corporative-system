namespace Domain.Logic.Services.Fiscalizacao.DefesaRecurso
{
    using Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using Architecture;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Interfaces.Repository.Modules.Fiscalizacao.DefesaRecurso;

    public class ArtDefesaRecursoService : BaseService<ArtRrtDefesaRecurso>, IArtRrtDefesaRecursoService
    {
        private readonly IArtRrtDefesaRecursoRepository artDefesaRecursoRepository;

        public ArtDefesaRecursoService(IArtRrtDefesaRecursoRepository artDefesaRecursoRepository) : base(artDefesaRecursoRepository)
        {
            this.artDefesaRecursoRepository = artDefesaRecursoRepository;
        }
    }
}