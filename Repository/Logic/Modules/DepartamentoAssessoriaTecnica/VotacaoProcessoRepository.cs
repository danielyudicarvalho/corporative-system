namespace Repository.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using IDepartamentoAssessoriaTecnica;

    public class VotacaoProcessoRepository : RepositorioGenerico<VotacaoProcesso, AtendimentoContext>, IVotacaoProcessoRepository
    {
    }
}
