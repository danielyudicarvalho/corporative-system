namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;

    public class ArtRrtAtividadeResponsavelFichaVisitaMap : EntityTypeConfiguration<ArtRrtAtividadeResponsavelFichaVisita>
    {
        public ArtRrtAtividadeResponsavelFichaVisitaMap()
        {
            // Primary Key
            HasKey(t => t.ArtRrtAtividadeResponsavelFichaVisitaID);

            Property(t => t.AtividadeResponsavelFichaVisitaID).IsRequired();
            Property(t => t.NumeroArtRrt).HasMaxLength(21);

            // Table & Column Mappings
            ToTable("ArtRrtAtividadeResponsavelFichaVisita");
            Property(t => t.ArtRrtAtividadeResponsavelFichaVisitaID).HasColumnName("ArtRrtAtividadeResponsavelFichaVisitaID");
            Property(t => t.AtividadeResponsavelFichaVisitaID).HasColumnName("AtividadeResponsavelFichaVisitaID");
            Property(t => t.ArtID).HasColumnName("ArtID");
            Property(t => t.NumeroArtRrt).HasColumnName("NumeroArtRrt");

            HasRequired(x => x.AtividadeResponsavelFichaVisita).WithMany(x => x.ArtsRrtsAtividadeResponsavelFichaVisita).HasForeignKey(x => x.AtividadeResponsavelFichaVisitaID);
            HasOptional(x => x.Art).WithMany().HasForeignKey(x => x.ArtID);
        }
    }
}