namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.Data.Entity.ModelConfiguration;

    public class GrupoClassificacaoAtividadeArtMap : EntityTypeConfiguration<GrupoClassificacaoAtividadeArt>
    {
        public GrupoClassificacaoAtividadeArtMap()
        {
            // Primary Key
            this.HasKey(t => t.GrupoClassificacaoAtividadeArtID);

            // Properties
            this.Property(t => t.Descricao).IsRequired().HasMaxLength(200);

            // Table & Column Mappings
            this.ToTable("GrupoClassificacaoAtividadeArt");
            this.Property(t => t.GrupoClassificacaoAtividadeArtID).HasColumnName("GrupoClassificacaoAtividadeArtID");
            this.Property(t => t.Descricao).HasColumnName("Descricao");
            this.Property(t => t.GaleraCodigo).HasColumnName("GaleraCodigo");

            // Relationships
        }
    }
}
