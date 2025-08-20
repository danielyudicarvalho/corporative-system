namespace Repository.Logic.Modules.Galera
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using IGalera;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtGaleraRepository : RepositorioGenerico<ArtSistemaLegado, GaleraInformaticaaContext>, IArtGaleraRepository
    {
        public List<ArtSistemaLegado> ObterArtsPorNumeroPorCpfProfissional(string numeroArt, string cpf)
        {
            return ObterSomente(x => x.NumeroArt == numeroArt && x.Profissional.CPF == cpf).ToList();
        }
    }
}