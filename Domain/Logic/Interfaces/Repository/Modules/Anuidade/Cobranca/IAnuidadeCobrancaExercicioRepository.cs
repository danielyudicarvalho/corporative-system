namespace Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca
{
    using Architecture;
    using Entities.Anuidade.Cobranca;
    using System.Collections.Generic;

    public interface IAnuidadeCobrancaExercicioRepository : IBaseRepositorio<AnuidadeCobrancaExercicio>
    {
        List<int> ObterExerciciosUtilizados();
    }
}