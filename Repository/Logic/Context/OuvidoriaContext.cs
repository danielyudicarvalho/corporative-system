namespace Repository.Logic.Context
{
    using Domain.Logic.Entities.Financeiro;
    using System.Data.Entity;
    using Data.Logic.Context;
    public class OuvidoriaContext : ECreaContext
    {
        public DbSet<GrupoParticionamento> GrupoParticionamento { get; set; }

    }
}



