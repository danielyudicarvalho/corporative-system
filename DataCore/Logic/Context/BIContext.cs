namespace DataCore.Logic.Context
{
    using Domain.Logic.Entities.BI.Art;
    using Mapping.Logic.Modules.BI.Art;

    public class BIContext : DbContext
    {
        public BIContext(DbContextOptions<BIContext> options) : base(options)
        {
        }

        public BIContext() { }

        public DbSet<ArtGerencial> ArtGerencial { get; set; }
        public DbSet<ArtContratanteDadosObraGerencial> ArtContratanteDadosObraGerencial { get; set; }
        public DbSet<ArtEnderecoGerencial> ArtEnderecoGerencial { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            new ArtGerencialMap(modelBuilder.Entity<ArtGerencial>());
            new ArtContratanteDadosObraGerencialMap(modelBuilder.Entity<ArtContratanteDadosObraGerencial>());
            new ArtEnderecoGerencialMap(modelBuilder.Entity<ArtEnderecoGerencial>());

            base.OnModelCreating(modelBuilder);
        }
    }
}