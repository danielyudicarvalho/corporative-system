namespace Repository.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using IDepartamentoAssessoriaTecnica;
    using System.Linq;

    public class AreaDiligenciaRepository : RepositorioGenerico<AreaDiligencia, AtendimentoContext>, IAreaDiligenciaRepository
    {
        public IQueryable<AreaDiligencia> ObterTodosUtilizadosEmDiligencias()
        {
            return ObterSomente(ad => ad.Diligencias.Any()).OrderBy(ad => ad.Area.Descricao);
        }
    }
}