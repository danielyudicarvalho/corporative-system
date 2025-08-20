namespace Repository.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using IDepartamentoAssessoriaTecnica;

    public class HistoricoRelatoRepository : RepositorioGenerico<HistoricoRelato, AtendimentoContext>, IHistoricoRelatoRepository
    {
    }
}
