using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using Domain.Logic.Entities.GestaoPessoal.VetorRH;
using Mapping.Logic.Modules.GestaoPessoal.VetorRH;

namespace Data.Logic.Context
{
    public class VetorRHContext : DbContext
    {
        public VetorRHContext() : base("name=vetorRHEntities")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<CodigoCalculo> CodigoCalculo { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();

            modelBuilder.Configurations.Add(new CodigoCalculoMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
