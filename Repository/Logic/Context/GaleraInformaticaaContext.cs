namespace Repository.Logic.Context
{
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;
    using Mapping.Logic.Modules.SistemaLegado;
    using Mapping.Logic.Modules.SistemaLegado.Financeiro;

    public class GaleraInformaticaaContext : DbContext
    {
        public GaleraInformaticaaContext() : base("name=galeraInformaticaEntities")
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();

            modelBuilder.Configurations.Add(new TituloProfissionalSistemaLegadoMap());
            modelBuilder.Configurations.Add(new SituacaoProfissionalGaleraMap());
            modelBuilder.Configurations.Add(new SituacaoProcessoJuridicoGaleraMap());
            modelBuilder.Configurations.Add(new RaGaleraMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaLegadoMap());
            modelBuilder.Configurations.Add(new ProfissionalEmpresaGaleraMap());
            modelBuilder.Configurations.Add(new ProcessoJuridicoGaleraMap());
            modelBuilder.Configurations.Add(new LocalizacaoNaiProcessoGaleraPocoMap());
            modelBuilder.Configurations.Add(new EmpresaGaleraMap());
            modelBuilder.Configurations.Add(new DiagnosticoGaleraMap());
            modelBuilder.Configurations.Add(new CulturaGaleraMap());
            modelBuilder.Configurations.Add(new AutoInfracaoProcessoGaleraMap());
            modelBuilder.Configurations.Add(new AtividadeArtGaleraMap());
            modelBuilder.Configurations.Add(new ArtWebGaleraMap());
            modelBuilder.Configurations.Add(new ArtGaleraMap());
            modelBuilder.Configurations.Add(new ArtContratanteGaleraMap());
            modelBuilder.Configurations.Add(new ArtAtividadeGaleraMap());
            modelBuilder.Configurations.Add(new RetnSegtuGaleraMap());
            modelBuilder.Configurations.Add(new BoletoRetornoGaleraMap());
            modelBuilder.Configurations.Add(new BoletoGaleraMap());
            modelBuilder.Configurations.Add(new AnuidadeProfissionalGaleraMap());
            modelBuilder.Configurations.Add(new AnuidadeParcelasGaleraMap());
            modelBuilder.Configurations.Add(new AnuidadeEmpresaGaleraMap());
            modelBuilder.Configurations.Add(new CDAGaleraMap());
            modelBuilder.Configurations.Add(new AtividadeArtSistemaLegadoMap());
            modelBuilder.Configurations.Add(new ClassificacaoArtSistemaLegadoMap());
            modelBuilder.Configurations.Add(new ClassificacaoArtWebSistemaLegadoMap());
            modelBuilder.Configurations.Add(new NivelArtSistemaLegadoMap());
            modelBuilder.Configurations.Add(new UnidadeMedidaArtSistemaLegadoMap());
            modelBuilder.Configurations.Add(new ArtCidadeSistemaLegadoMap());
            modelBuilder.Configurations.Add(new ArtEntidadeSistemaLegadoMap());
            modelBuilder.Configurations.Add(new ProfissionalTituloSistemaLegadoMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}