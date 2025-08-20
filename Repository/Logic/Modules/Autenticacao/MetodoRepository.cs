using Domain.Logic.Entities.Autenticacao;
using Repository.Logic.Modules.IAutenticacao;
using Repository.Architecture;
using Repository.Logic.Context;

namespace Repository.Logic.Modules.Autenticacao
{
    public class MetodoRepository : RepositorioGenerico<Metodo,AutenticacaoContext>, IMetodoRepository
    {
    }
}
