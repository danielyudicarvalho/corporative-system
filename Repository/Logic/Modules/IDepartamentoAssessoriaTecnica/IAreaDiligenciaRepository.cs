namespace Repository.Logic.Modules.IDepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IAreaDiligenciaRepository : IBaseRepositorio<AreaDiligencia>
    {
        IQueryable<AreaDiligencia> ObterTodosUtilizadosEmDiligencias();
    }
}