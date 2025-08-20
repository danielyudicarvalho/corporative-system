namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario
{
    using Entities.Receituario;
    using Architecture;

    public interface INumeroBlocoReceitaAgronomicaRepository : IBaseRepositorio<NumeroBlocoReceitaAgronomica>
    {
        int ObterTotalDeNumerosJaGeradosPorBlocoAtivoPorProfissional(int profissionalSistemaID);

        string ObterMaiorNumeroGeradoNoExercicioPorProfissional(int profissionalSistemaID);

        string ObterMenorNumeroGeradoNoExercicioPorProfissional(int profissionalSistemaID);
    }
}