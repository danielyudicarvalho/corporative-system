using Domain.Logic.Entities.Art;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IArt;

namespace Repository.Logic.Modules.Art
{

    public class UnidadeAdministrativaRepository : RepositorioGenerico<UnidadeAdministrativa, CadastroContext>, IUnidadeAdministrativaRepository
    {
    }
}
