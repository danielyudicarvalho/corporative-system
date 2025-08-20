namespace Repository.Logic.Modules.Atendimento
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Atendimento;
    using IAtendimento;

    public class ProcessoRepository : RepositorioGenerico<Processo, AtendimentoContext>, IProcessoRepository
    {
    }
}