namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;

    public interface IMonitorarProcessoAdministrativoService : IBaseProcessoAdministrativoService
    {
        ProcessoAdministrativo InserirMonitor(ProcessoAdmMonitor monitor, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo ExcluirMonitor(ProcessoAdmMonitor monitor, UsuarioLogado usuarioLogado);
    }
}