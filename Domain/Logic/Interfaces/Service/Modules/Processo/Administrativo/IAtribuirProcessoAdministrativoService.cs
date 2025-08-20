using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    public interface IAtribuirProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo Atribuir(int processoAdministrativoID, int usuarioAtribuicaoID,UsuarioLogado usuarioLogado);
    }
}
