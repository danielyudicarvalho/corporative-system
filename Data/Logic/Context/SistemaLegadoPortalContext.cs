namespace Data.Logic.Context
{
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;
    using Mapping.Logic.Modules.SistemaLegado.Portal;
    public class SistemaLegadoPortalContext : DbContext
    {
        public SistemaLegadoPortalContext() : base("name=legadoPortalcreamsEntities")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();

            modelBuilder.Configurations.Add(new UsuarioPortalLegadoMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}