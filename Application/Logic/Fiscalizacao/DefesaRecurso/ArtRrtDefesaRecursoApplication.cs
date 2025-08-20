namespace Application.Logic.Fiscalizacao.DefesaRecurso
{
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Architecture;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using Interfaces.Modules.Fiscalizacao.DefesaRecurso;

    public class ArtRrtDefesaRecursoApplication : BaseApplication<ArtRrtDefesaRecurso>, IArtRrtDefesaRecursoApplication
    {
        private readonly IArtRrtDefesaRecursoService artRrtDefesaRecursoService;

        public ArtRrtDefesaRecursoApplication(IArtRrtDefesaRecursoService artRrtDefesaRecursoService)
        {
            this.artRrtDefesaRecursoService = artRrtDefesaRecursoService;
        }
    }
}