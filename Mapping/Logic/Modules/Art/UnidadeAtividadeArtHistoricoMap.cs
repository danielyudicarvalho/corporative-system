namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class UnidadeAtividadeArtHistoricoMap : EntityTypeConfiguration<UnidadeAtividadeArtHistorico>
    {
        public UnidadeAtividadeArtHistoricoMap()
        {
            HasKey(t => t.UnidadeAtividadeArtHistoricoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("UnidadeAtividadeArtHistorico", "dbo");

            HasRequired(t => t.UnidadeAtividadeArt).WithMany(t => t.Historicos).HasForeignKey(t => t.UnidadeAtividadeArtID);
            HasRequired(t => t.NovaUnidadeAtividadeArt).WithMany().HasForeignKey(t => t.NovaUnidadeAtividadeArtID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioID);
        }
    }
}