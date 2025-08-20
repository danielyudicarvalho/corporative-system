namespace Data.Logic.Modules.Atendimento.Processo
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    public class ProcessoPessoaFisicaRepository : BaseRepositorio<ProcessoPessoaFisica, ECreaContext>, IProcessoPessoaFisicaRepository
    {
    }
}
