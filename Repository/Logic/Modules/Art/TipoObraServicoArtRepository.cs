using Domain.Logic.Entities.Art.Tos;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IArt;

namespace Repository.Logic.Modules.Art
{
    public class TipoObraServicoArtRepository : RepositorioGenerico<TipoObraServicoArt,CadastroContext>, ITipoObraServicoArtRepository
    {
    }
}
