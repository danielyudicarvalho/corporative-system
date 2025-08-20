namespace Data.Logic.Modules.Fiscalizacao.DefesaRecurso
{
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.DefesaRecurso;
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Context;

    public class DefesaRecursoRepository : BaseRepositorio<DefesaRecurso, ECreaContext>, IDefesaRecursoRepository
    {
        public bool ExisteRelatorio(int? id)
        {
            return Existe(x => x.DefesaRecursoID == id);
        }
    }
}
