namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.Data.Entity.ModelConfiguration;

    public class SolicitacaoItemArtMap : EntityTypeConfiguration<SolicitacaoItemArt>
    {
        public SolicitacaoItemArtMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoItemArtID);

            // Properties
            Property(t => t.NumeroArt).IsRequired().HasMaxLength(21);
            Property(t => t.TipoArt).IsRequired().HasMaxLength(50);
            Property(t => t.Contratante).IsRequired();

            // Table & Column Mappings
            ToTable("SolicitacaoItemArt");
            Property(t => t.SolicitacaoItemArtID).HasColumnName("SolicitacaoItemArtID");
            Property(t => t.SolicitacaoID).HasColumnName("SolicitacaoID");
            Property(t => t.NumeroArt).HasColumnName("NumeroArt");
            Property(t => t.TipoArt).HasColumnName("TipoArt");
            Property(t => t.Contratante).HasColumnName("Contratante");
            Property(t => t.ArtID).HasColumnName("ArtID");

            // Relationships
            HasRequired(x => x.Solicitacao).WithMany(x => x.Arts).HasForeignKey(x => x.SolicitacaoID);
            HasOptional(x => x.Art).WithMany(x => x.SolicitacoesItemArt).HasForeignKey(x => x.ArtID);
        }
    }
}