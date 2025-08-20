namespace Repository.Logic.Modules.Galera
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using IGalera;

    public class ArtAtividadeGaleraRepository : RepositorioGenerico<ArtAtividadeGaleraPoco, GaleraInformaticaaContext>, IArtAtividadeGaleraRepository
    {
    }
}