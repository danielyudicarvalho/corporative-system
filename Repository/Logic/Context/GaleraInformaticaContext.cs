namespace Repository.Logic.Context
{
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Mapping.Galera;
    using Mapping.Galera.Financeiro;
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;

    public class GaleraInformaticaContext : DbContext
    {
        public DbSet<EmpresaGaleraPoco> Empresas { get; set; }
        public DbSet<ProfissionalGaleraPoco> Profissionais { get; set; }
        public DbSet<ArtWebGaleraPoco> Arts { get; set; }
        public DbSet<RaGaleraPoco> Ras { get; set; }
        public DbSet<TituloGaleraPoco> Titulos { get; set; }
        public DbSet<ArtAtividadeGaleraPoco> ArtAtividades { get; set; }
        public DbSet<ArtContratanteGaleraPoco> ArtContratantes { get; set; }
        public DbSet<BoletoGaleraPoco> Boletos { get; set; }
        public DbSet<AnuidadeProfissionalGaleraPoco> Anuidades { get; set; }
        public DbSet<ProfissionalEmpresaGaleraPoco> ProfissionaisEmpresa { get; set; }
        public DbSet<SituacaoResponsavelGaleraPoco> SituacoesProfissional { get; set; }
        public DbSet<AutoInfracaoProcessoGaleraPoco> NaiProcesso { get; set; }

        static GaleraInformaticaContext()
        {
            Database.SetInitializer<GaleraInformaticaContext>(null);
        }

        public GaleraInformaticaContext() : base("name=galeraInformaticaEntities")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();
            modelBuilder.Configurations.Add(new EmpresaGaleraMap());
            modelBuilder.Configurations.Add(new ProfissionalGaleraMap());
            modelBuilder.Configurations.Add(new ArtWebGaleraMap());
            modelBuilder.Configurations.Add(new RaGaleraMap());
            modelBuilder.Configurations.Add(new TituloGaleraMap());
            modelBuilder.Configurations.Add(new ArtAtividadeGaleraMap());
            modelBuilder.Configurations.Add(new ArtContratanteGaleraMap());
            modelBuilder.Configurations.Add(new BoletoGaleraMap());
            modelBuilder.Configurations.Add(new BoletoRetornoGaleraMap());
            modelBuilder.Configurations.Add(new AnuidadeProfissionalGaleraMap());
            modelBuilder.Configurations.Add(new AnuidadeEmpresaGaleraMap());
            modelBuilder.Configurations.Add(new ProfissionalEmpresaGaleraMap());
            modelBuilder.Configurations.Add(new SituacaoProfissionalGaleraMap());
            modelBuilder.Configurations.Add(new AutoInfracaoProcessoGaleraMap());
            modelBuilder.Configurations.Add(new LocalizacaoNaiProcessoGaleraPocoMap());
            modelBuilder.Configurations.Add(new ProcessoJuridicoGaleraMap());
            modelBuilder.Configurations.Add(new SituacaoProcessoJuridicoGaleraMap());
            modelBuilder.Configurations.Add(new ArtGaleraMap());
            modelBuilder.Configurations.Add(new AtividadeArtGaleraMap());
            modelBuilder.Configurations.Add(new AnuidadeParcelasGaleraMap());
            modelBuilder.Configurations.Add(new RetnSegtuGaleraMap());
        }
    }
}