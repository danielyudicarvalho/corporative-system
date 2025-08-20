namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.DefesaRecurso
{
    using Entities.Fiscalizacao.DefesaRecurso;
    using Architecture;

    public interface IDefesaRecursoRepository : IBaseRepositorio<DefesaRecurso>
    {
        bool ExisteRelatorio(int? id);
    }
}