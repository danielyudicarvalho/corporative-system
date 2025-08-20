namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Processo.Administrativo;

    public interface INovoProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo Novo(ProcessoAdministrativo processoAdministrativo, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo Novo(ProcessoAdministrativo processoAdministrativo, Protocolo protocolo, UsuarioLogado usuarioLogado);
    }
}