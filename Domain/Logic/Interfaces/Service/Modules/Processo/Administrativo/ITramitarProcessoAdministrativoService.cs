namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Architecture;
    public interface ITramitarProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo Tramitar(ProcessoAdmTramitar processoTramitar, UsuarioLogado usuarioLogado);
    }
}
