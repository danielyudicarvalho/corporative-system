using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Autenticacao
{
    public interface IPerfilService : IBaseService <Perfil>
    {
        Perfil Inserir(Perfil perfil, UsuarioLogado usuarioLogado);
        Perfil Editar(Perfil perfil, UsuarioLogado usuarioLogado);
        Perfil Cancelar(int perfilID, UsuarioLogado usuarioLogado);
        Perfil ObterPorID(int perfilID);
    }
}
