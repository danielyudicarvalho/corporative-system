namespace Repository.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using Architecture;
    using Context;
    using IAtendimento;

    public class HistoricoProcessoRepository : RepositorioGenerico<HistoricoProcesso, AtendimentoContext>, IHistoricoProcessoRepository
    {
    }
}
