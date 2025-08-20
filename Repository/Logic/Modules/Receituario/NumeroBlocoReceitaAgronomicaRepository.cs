namespace Repository.Logic.Modules.Receituario
{
    using Domain.Logic.Entities.Receituario;
    using Architecture;
    using Context;
    using IReceiturario;

    public class NumeroBlocoReceitaAgronomicaRepository : RepositorioGenerico<NumeroBlocoReceitaAgronomica, ReceituarioContext>, INumeroBlocoReceitaAgronomicaRepository
    {
    }
}
