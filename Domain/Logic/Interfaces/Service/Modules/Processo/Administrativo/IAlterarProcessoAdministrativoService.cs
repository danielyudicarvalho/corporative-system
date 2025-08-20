namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Entities.Processo.Administrativo;
    using Architecture;
    using Entities.Autenticacao;

    public interface IAlterarProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo ObterParaAlterar(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo Alterar(ProcessoAdministrativo processoAdministrativo, UsuarioLogado usuarioLogado);
    }
}