namespace Data.Logic.Context
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Mapping.Logic.Modules.Cadastro.Arquivo.Anexo;
    using System.Data.Common;
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;

    public class ArquivoContext : DbContext
    {
        public DbSet<Anexo> Anexo { get; set; }

        public DbSet<AnexoArquivo> AnexoArquivo { get; set; }

        public ArquivoContext(DbConnection connection, bool contextOwnsConnection) : base(connection, contextOwnsConnection)
        {
            InicializaContext();
        }

        public ArquivoContext(string versao) : base("name=" + versao)
        {
            InicializaContext();
        }

        public ArquivoContext() : base("name=eCreaArqEntities")
        {
            InicializaContext();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();
            modelBuilder.Configurations.Add(new AnexoMap());
            modelBuilder.Configurations.Add(new AnexoArquivoMap());
            base.OnModelCreating(modelBuilder);
        }

        private void InicializaContext()
        {
            Database.SetInitializer<ArquivoContext>(null);
        }
    }
}
