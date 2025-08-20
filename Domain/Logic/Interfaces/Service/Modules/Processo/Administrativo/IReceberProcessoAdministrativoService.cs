namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;

    public interface IReceberProcessoAdministrativoService : IBaseProcessoAdministrativoService
    {
        ProcessoAdministrativo Receber(int processoAdministrativoID, UsuarioLogado usuarioLogado);
    }
}