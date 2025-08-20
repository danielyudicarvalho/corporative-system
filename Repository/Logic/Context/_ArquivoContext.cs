namespace Repository.Logic.Context
{
    using System.Data.Common;
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Mapping.Logic.Modules.Cadastro.Arquivo.Anexo;

    public class _ArquivoContext : DbContext
    {
        public DbSet<Anexo> Anexo { get; set; }
        public  DbSet<AnexoArquivo> AnexoArquivo { get; set; }
        public _ArquivoContext(DbConnection connection, bool contextOwnsConnection) : base(connection, contextOwnsConnection)
        {
            InicializaContext();
        }

        public _ArquivoContext(string versao) : base("name=" + versao)
        {
            InicializaContext();
        }

        public _ArquivoContext() : base("name=eCreaArqEntities")
        {
            InicializaContext();
        }

        private void InicializaContext()
        {
            Database.SetInitializer<_ArquivoContext>(null);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();
            modelBuilder.Configurations.Add(new AnexoMap());
            modelBuilder.Configurations.Add(new AnexoArquivoMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
