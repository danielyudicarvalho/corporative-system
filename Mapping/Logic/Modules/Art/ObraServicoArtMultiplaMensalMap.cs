namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ObraServicoArtMultiplaMensalMap : EntityTypeConfiguration<ObraServicoArtMultiplaMensal>
    {
        public ObraServicoArtMultiplaMensalMap()
        {
            // Primary Key
            HasKey(t => t.ContratanteArtID);

            // Properties
            Property(t => t.ContratanteArtID).IsRequired();
            Property(t => t.NumeroDocumento).IsOptional().HasMaxLength(50);
            Property(t => t.ConvenioID).IsOptional();

            // Table & Column Mappings
            ToTable("ObraServicoArtMultiplaMensal");
            Property(t => t.ContratanteArtID).HasColumnName("ContratanteArtID");
            Property(t => t.TipoDocumentoValorID).HasColumnName("TipoDocumentoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NumeroDocumento).HasColumnName("NumeroDocumento");
            Property(t => t.DataInicio).HasColumnName("DataInicio");
            Property(t => t.PrevisaoTermino).HasColumnName("PrevisaoTermino");
            Property(t => t.ConvenioID).HasColumnName("ConvenioID");

            // Relationships

            HasOptional(x => x.Convenio).WithMany(x=>x.ArtsMultiplaMensais).HasForeignKey(u => u.ConvenioID);
        }
    }
}
