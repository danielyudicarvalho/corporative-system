namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ContratanteArtMap : EntityTypeConfiguration<ContratanteArt>
    {
        public ContratanteArtMap()
        {
            // Primary Key
            HasKey(t => t.ContratanteArtID);

            // Properties
            Property(t => t.NomeContratante).IsRequired().HasMaxLength(170);
            Property(t => t.CpfCnpjContratante).IsOptional().HasMaxLength(14);

            // Table & Column Mappings
            ToTable("ContratanteArt");
            Property(t => t.ContratanteArtID).HasColumnName("ContratanteArtID");
            Property(t => t.ArtID).HasColumnName("ArtID");
            Property(t => t.NomeContratante).HasColumnName("NomeContratante");
            Property(t => t.CpfCnpjContratante).HasColumnName("CpfCnpjContratante");
            Property(t => t.TipoContratanteValorID).HasColumnName("TipoContratanteValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.EnderecoArtID).HasColumnName("EnderecoArtID");
            Property(t => t.ContratanteSubstituidoID).HasColumnName("ContratanteSubstituidoID");

            // Relationships
            HasRequired(x => x.Art).WithMany(t => t.Contratantes).HasForeignKey(x => x.ArtID);
            HasRequired(x => x.EnderecoArt).WithMany(x => x.Contratantes).HasForeignKey(x => x.EnderecoArtID);
            HasOptional(t => t.ObraServicoArt).WithRequired(t => t.ContratanteArt);
            HasOptional(t => t.ObraServicoArtMultiplaMensal).WithRequired(t => t.ContratanteArt);
            HasOptional(t => t.VinculoContratual).WithRequired(t => t.ContratanteArt);
            HasOptional(t => t.ContratanteSubstituido).WithMany().HasForeignKey(t => t.ContratanteSubstituidoID);
        }
    }
}
