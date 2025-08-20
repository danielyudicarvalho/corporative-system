using Domain.Logic.Entities.Autenticacao;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAutenticacao;

namespace Repository.Logic.Modules.Autenticacao
{
    public class GrupoAcessoPerfilRepository : RepositorioGenerico<GrupoAcessoPerfil, AutenticacaoContext>, IGrupoAcessoPerfilRepository
    {
    }
}
