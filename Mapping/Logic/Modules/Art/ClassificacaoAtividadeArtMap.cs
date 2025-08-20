namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.Data.Entity.ModelConfiguration;

    public class ClassificacaoAtividadeArtMap : EntityTypeConfiguration<ClassificacaoAtividadeArt>
    {
        public ClassificacaoAtividadeArtMap()
        {
            // Primary Key
            this.HasKey(t => t.ClassificacaoAtividadeArtID);

            // Properties
            this.Property(t => t.Descricao).IsRequired().HasMaxLength(200);

            // Table & Column Mappings
            this.ToTable("ClassificacaoAtividadeArt");
            this.Property(t => t.ClassificacaoAtividadeArtID).HasColumnName("ClassificacaoAtividadeArtID");
            this.Property(t => t.GrupoClassificacaoAtividadeArtID).HasColumnName("GrupoClassificacaoAtividadeArtID");
            this.Property(t => t.Descricao).HasColumnName("Descricao");
            this.Property(t => t.GaleraCodigo).HasColumnName("GaleraCodigo");

            // Relationships
            this.HasRequired(t => t.GrupoClassificacaoAtividadeArt).WithMany(t => t.Classificacoes).HasForeignKey(d => d.GrupoClassificacaoAtividadeArtID);
        }
    }
}
