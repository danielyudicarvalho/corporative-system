namespace Data.Logic.Context
{
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using Mapping.Logic.Modules.Art;
    using Mapping.Logic.Modules.Cadastro.PF.Profissional;
    using System.Data.Entity;

    public class ECreaJsonContext : DbContext
    {
        public ECreaJsonContext() : base("name=eCreaJsonEntities") { }

        //public ECreaJsonContext() { }

        //public ECreaJsonContext(string stringConexao) : base(stringConexao) { }

        public DbSet<ArtJsonSincronizacaoMobile> ArtJsonSincronizacaoMobile { get; set; }
        public DbSet<ProfissionalSistemaJsonSincronizacaoMobile> ProfissionalSistemaJsonSincronizacaoMobile { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            new ArtJsonSincronizacaoMobileMap(modelBuilder.Entity<ArtJsonSincronizacaoMobile>());
            new ProfissionalSistemaJsonSincronizacaoMobileMap(modelBuilder.Entity<ProfissionalSistemaJsonSincronizacaoMobile>());

            base.OnModelCreating(modelBuilder);
        }
    }
}