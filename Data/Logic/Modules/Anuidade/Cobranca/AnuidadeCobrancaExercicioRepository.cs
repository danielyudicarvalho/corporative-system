namespace Data.Logic.Modules.Anuidade.Cobranca
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using System.Collections.Generic;
    using System.Linq;

    public class AnuidadeCobrancaExercicioRepository : BaseRepositorio<AnuidadeCobrancaExercicio, ECreaContext>, IAnuidadeCobrancaExercicioRepository
    {
        public List<int> ObterExerciciosUtilizados()
        {
            return ObterTodos().GroupBy(e => e.Exercicio).Select(e => e.Key).ToList();
        }
    }
}