using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IArt;
using Domain.Logic.Entities.Art.Tos;

namespace Repository.Logic.Modules.Art
{
    public class GrupoArtRepository : RepositorioGenerico<GrupoArt,CadastroContext>, IGrupoArtRepository
    {
    }
}
