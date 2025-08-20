using Domain.Logic.Entities.Autenticacao;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAutenticacao;

namespace Repository.Logic.Modules.Autenticacao
{
    public class ModuloRepository : RepositorioGenerico<Modulo,AutenticacaoContext>, IModuloRepository
    {
    }
}
