namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AtividadeResponsavelFichaVisitaMap : EntityTypeConfiguration<AtividadeResponsavelFichaVisita>
    {
        public AtividadeResponsavelFichaVisitaMap()
        {
            HasKey(t => t.AtividadeResponsavelFichaVisitaID);

            Property(t => t.TipoExecucaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.FaseExecucaoFiscalizacaoID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ModalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AtividadeResponsavelFichaVisita", "dbo");

            HasMany(t => t.AreasModalidade).WithMany().Map(m =>
            {
                m.ToTable("AreaAtividadeResponsavelFichaVisita");
                m.MapLeftKey("AtividadeResponsavelFichaVisitaID");
                m.MapRightKey("AreaID");
            });
            HasRequired(x => x.ResponsavelFichaVisita).WithMany(x => x.Atividades).HasForeignKey(x => x.ResponsavelFichaVisitaID);
            HasOptional(x => x.AtividadeFiscalizada).WithMany(x => x.AtividadesResponsavel).HasForeignKey(x => x.AtividadeFiscalizadaID);
            HasOptional(x => x.FaseExecucaoFiscalizacao).WithMany().HasForeignKey(x => x.FaseExecucaoFiscalizacaoID);
            HasOptional(x => x.UnidadeMedidaArea).WithMany().HasForeignKey(x => x.UnidadeMedidaAreaID);
        }
    }
}