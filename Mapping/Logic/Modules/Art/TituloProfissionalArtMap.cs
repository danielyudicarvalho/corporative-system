namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.Data.Entity.ModelConfiguration;

    public class TituloProfissionalArtMap : EntityTypeConfiguration<TituloProfissionalArt>
    {
        public TituloProfissionalArtMap()
        {
            // Primary Key
            HasKey(t => t.TituloProfissionalArtID);

            // Properties

            // Table & Column Mappings
            ToTable("TituloProfissionalArt");
            Property(t => t.TituloProfissionalArtID).HasColumnName("TituloProfissionalArtID");
            Property(t => t.ProfissionalTituloID).HasColumnName("ProfissionalTituloID");
            Property(t => t.ArtID).HasColumnName("ArtID");

            Ignore(x => x.Excluir);

            // Relationships
            HasRequired(x => x.Art).WithMany(t => t.Titulos).HasForeignKey(x => x.ArtID);
            HasRequired(x => x.ProfissionalTitulo).WithMany(t => t.TitulosArt).HasForeignKey(x => x.ProfissionalTituloID);
        }
    }
}
