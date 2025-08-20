namespace Data.Logic.Modules.SistemaLegado.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using System.Linq;

    public class ArtCidadeSistemaLegadoRepository : BaseRepositorio<ArtCidadeSistemaLegado, SistemaLegadoContext>, IArtCidadeSistemaLegadoRepository
    {
        public IQueryable<ArtCidadeSistemaLegado> ObterMunicipiosPorUF(EUF uf)
        {
            return ObterSomente(x => x.Uf == uf.ToString()).OrderBy(m => m.Cidade);
        }
    }
}