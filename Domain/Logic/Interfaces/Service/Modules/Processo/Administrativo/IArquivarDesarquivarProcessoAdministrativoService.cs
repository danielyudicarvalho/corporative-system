namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;

    public interface IArquivarDesarquivarProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo Arquivar(int processoAdministrativoID,int processoMotivoID, string justificativa, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo Arquivar(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado);
        ProcessoAdministrativo Desarquivar(ProcessoAdministrativo processoAdministrativoTela, UsuarioLogado usuarioLogado);
    }
}