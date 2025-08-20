namespace Repository.Logic.Modules.Galera.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera.Financeiro;
    using IGalera.IFinanceiro;

    public class AnuidadeParcelasGaleraRepository : RepositorioGenerico<AnuidadeParcelasGalera, GaleraInformaticaaContext>, IAnuidadeParcelasGaleraRepository
    {
    }
}