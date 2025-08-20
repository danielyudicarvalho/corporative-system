namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    public interface IAnexoProcessoAdministrativoService : IBaseProcessoAdministrativoService
    {
        ProcessoAdministrativo AnexarProcesso(int processoAdministrativoID, string numeroProcessoAnexado, UsuarioLogado usuarioLogado);

        ProcessoAdministrativo RemoverProcessoAnexo(int processoAdministrativoID,int processoAnexadoID, string numeroProcessoAnexado, UsuarioLogado usuarioLogado);
    }
}
