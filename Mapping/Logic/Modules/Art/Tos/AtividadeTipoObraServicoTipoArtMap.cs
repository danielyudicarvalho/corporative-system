namespace Mapping.Logic.Modules.Art.Tos
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Art.Tos;
    public class AtividadeTipoObraServicoTipoArtMap : EntityTypeConfiguration<AtividadeTipoObraServicoTipoArt>
    {
        public AtividadeTipoObraServicoTipoArtMap()
        {
            HasKey(x => new {x.AtividadeArtID, x.TipoObraServicoArtID, x.TipoArtValorID});

            ToTable("AtividadeTipoObraServicoTipoArt", "dbo");

            Property(x => x.TipoArtValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.TipoObraServicoArt).WithMany(x => x.AtividadesArt)
                .HasForeignKey(x => x.TipoObraServicoArtID);

            HasRequired(x => x.AtividadeArt).WithMany().HasForeignKey(x => x.AtividadeArtID);
        }

    }
}
