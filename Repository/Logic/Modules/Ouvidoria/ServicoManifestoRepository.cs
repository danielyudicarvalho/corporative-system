using Domain.Logic.Entities.Ouvidoria;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IOuvidoria;

namespace Repository.Logic.Modules.Ouvidoria
{
    public class ServicoManifestoRepository : RepositorioGenerico<ServicoManifesto, OuvidoriaContext>, IServicoManifestoRepository
    {
    }
}