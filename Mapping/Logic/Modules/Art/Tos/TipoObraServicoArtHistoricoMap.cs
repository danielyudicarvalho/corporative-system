namespace Mapping.Logic.Modules.Art.Tos
{
    using Domain.Logic.Entities.Art.Tos;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class TipoObraServicoArtHistoricoMap : EntityTypeConfiguration<TipoObraServicoArtHistorico>
    {
        public TipoObraServicoArtHistoricoMap()
        {
            HasKey(x => x.TipoObraServicoArtIHistoricoID);

            ToTable("TipoObraServicoArtHistorico", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.TipoObraServicoArt).WithMany(x => x.Historicos).HasForeignKey(x => x.TipoObraServicoArtID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.NovoTipoObraServicoArt).WithMany().HasForeignKey(x => x.NovoTipoObraServicoArtID);
        }
    }
}