namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Entities.Processo.Administrativo;
    using Architecture;

    public interface IBaseProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo ObterPorId(int processoAdministrativoID);
    }
}