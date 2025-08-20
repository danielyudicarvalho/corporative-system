namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Galera;
    using System.Linq;

    public interface IArtCidadeSistemaLegadoRepository : IBaseRepositorio<ArtCidadeSistemaLegado>
    {
        IQueryable<ArtCidadeSistemaLegado> ObterMunicipiosPorUF(EUF uf);
    }
}