using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo;

namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    public interface IRelacionarProcessoAdministrativoService : IBaseProcessoAdministrativoService
    {
        ProcessoAdministrativo RelacionarProcesso(int processoAdministrativoID, string numeroProcessoRelacionado, UsuarioLogado usuarioLogado);

        ProcessoAdministrativo ExcluirRelacionamento(int processoAdministrativoID, int processoAdmRelacionadoID,UsuarioLogado usuarioLogado);
    }
}
