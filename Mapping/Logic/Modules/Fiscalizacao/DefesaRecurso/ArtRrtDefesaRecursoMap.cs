namespace Mapping.Logic.Modules.Fiscalizacao.DefesaRecurso
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;

    public class ArtRrtDefesaRecursoMap : EntityTypeConfiguration<ArtRrtDefesaRecurso>
    {
        public ArtRrtDefesaRecursoMap()
        {
            // Primary Key
            HasKey(t => t.ArtRrtDefesaRecursoID);
            Property(t => t.Numero).HasMaxLength(50).IsRequired();
            Property(t => t.TipoArtValorID).IsOptional();
            Property(t => t.ArtID).IsOptional();
            Property(t => t.DefesaRecursoID).IsRequired();

            // Table & Column Mappings
            ToTable("ArtRrtDefesaRecurso");
            Property(t => t.ArtRrtDefesaRecursoID).HasColumnName("ArtRrtDefesaRecursoID");
            Property(t => t.Numero).HasColumnName("Numero");
            Property(t => t.TipoArtValorID).HasColumnName("TipoArtValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ArtID).HasColumnName("ArtID");
            Property(t => t.DefesaRecursoID).HasColumnName("DefesaRecursoID");

            HasOptional(x => x.Art).WithMany().HasForeignKey(x => x.ArtID);
            HasRequired(x => x.DefesaRecurso).WithMany(x => x.ArtsRrts).HasForeignKey(x => x.DefesaRecursoID);
        }
    }
}
