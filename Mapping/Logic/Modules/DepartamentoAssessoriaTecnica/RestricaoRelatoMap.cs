namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Data.Entity.ModelConfiguration;

    public class RestricaoRelatoMap : EntityTypeConfiguration<RestricaoRelato>
    {
        public RestricaoRelatoMap()
        {
            // Primary Key
            HasKey(t => t.RestricaoRelatoID);

            // Properties            
            this.Property(t => t.RelatoID).IsRequired();
            this.Property(t => t.AtividadeArtID).IsRequired();
            this.Property(t => t.TipoObraServicoArtID).IsRequired();
            this.Property(t => t.Motivo).IsRequired().HasMaxLength(500);

            // Table & Column Mappings
            ToTable("RestricaoRelato", "dbo");
            Property(t => t.RestricaoRelatoID).HasColumnName("RestricaoRelatoID");
            Property(t => t.RelatoID).HasColumnName("RelatoID");
            Property(t => t.AtividadeArtID).HasColumnName("AtividadeArtID");
            Property(t => t.TipoObraServicoArtID).HasColumnName("TipoObraServicoArtID");
            Property(t => t.TipoObraServicoComplementoArtID).HasColumnName("TipoObraServicoComplementoArtID");
            Property(t => t.Motivo).HasColumnName("Motivo");

            // Relationships
            HasRequired(x => x.Relato).WithMany(x => x.Restricoes).HasForeignKey(x => x.RelatoID);
            HasRequired(x => x.AtividadeArt).WithMany().HasForeignKey(x => x.AtividadeArtID);
            HasRequired(x => x.TipoObraServicoArt).WithMany().HasForeignKey(x => x.TipoObraServicoArtID);
            HasOptional(x => x.TipoObraServicoComplementoArt).WithMany().HasForeignKey(x => x.TipoObraServicoComplementoArtID);
        }
    }
}
