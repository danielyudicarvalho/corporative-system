namespace Data.Logic.Context
{
    using Domain.Logic.Entities.Autenticacao;
    using Mapping.Logic.Modules.Autenticacao;
    using System.Data.Entity;

    public class ECreaJwtContext : DbContext
    {
        public ECreaJwtContext() : base("name=eCreaJwtEntities") { }        

        public DbSet<Token> Token { get; set; }        

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new TokenMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}