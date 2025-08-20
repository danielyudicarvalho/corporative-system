namespace Repository.Logic.Modules.IGalera
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    using Domain.Logic.Entities.Galera;
    using System.Collections.Generic;

    public interface IArtGaleraRepository : IBaseRepositorio<ArtSistemaLegado>
    {
        List<ArtSistemaLegado> ObterArtsPorNumeroPorCpfProfissional(string numeroArt, string cpf);
    }
}