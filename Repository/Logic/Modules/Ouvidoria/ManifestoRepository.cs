namespace Repository.Logic.Modules.Ouvidoria
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Ouvidoria;
    using IOuvidoria;
    using System.Linq;

    public class ManifestoRepository : RepositorioGenerico<Manifesto, OuvidoriaContext>, IManifestoRepository
    {
        public IQueryable<Manifesto> ObterTodosPorInteressado(int pessoaID)
        {
            return ObterSomente(m => m.PessoaID == pessoaID);
        }
    }
}