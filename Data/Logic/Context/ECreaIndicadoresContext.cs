namespace Data.Logic.Context
{
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Mapping.Logic.Modules.Indicador.DividaAtiva;

    public class ECreaIndicadoresContext : DbContext
    {
        public ECreaIndicadoresContext() : base("name=eCreaIndicadoresEntities")
        {
        }
        public DbSet<IndicadorDividaAtivaAdmAReceber> IndicadorDividaAtivaAdmProcesso { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();
            modelBuilder.Configurations.Add(new IndicadorDividaAtivaAdmAReceberMap());
            modelBuilder.Configurations.Add(new IndicadorDividaAtivaExecutivaAReceberMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}