using System.Collections.Generic;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo;
using Domain.Logic.Interfaces.Service.Architecture;


namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    public interface ICredencialAcessoProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo AdicionarUsuario(int processoAdministrativoID, IList<int> IdUsuarios,UsuarioLogado usuarioLogado);

        ProcessoAdministrativo ExcluirUsuario(int processoAdministrativoID, int usuarioID, UsuarioLogado usuarioLogado);
    }
}
