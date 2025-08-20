namespace Data.Logic.Modules.Diaria
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;

    public class DiariaPrestacaoContaRepository : BaseRepositorio<DiariaPrestacaoConta, ECreaContext>, IDiariaPrestacaoContaRepository
    {
    }
}