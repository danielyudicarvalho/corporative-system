using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Art.Cub;

namespace Mapping.Logic.Modules.Art.Cub
{
    public class CubAtividadeTipoObraServicoArtMap : EntityTypeConfiguration<CubAtividadeTipoObraServicoArt>
    {
        public CubAtividadeTipoObraServicoArtMap()
        {
            HasKey(x => x.CubAtividadeTipoObraServicoArtID);

            ToTable("CubAtividadeTipoObraServicoArt", "dbo");

            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);


            HasRequired(a => a.AtividadeArt).WithMany().HasForeignKey(a => a.AtividadeArtID);
            HasRequired(a => a.TipoObraServicoArt).WithMany().HasForeignKey(a => a.TipoObraServicoArtID);
            HasRequired(a => a.UsuarioCadastro).WithMany().HasForeignKey(a => a.UsuarioCadastroID);
            HasOptional(a => a.TipoObraServicoArtComplemento).WithMany()
                .HasForeignKey(a => a.TipoObraServicoComplementoArtID);

            HasOptional(a => a.UsuarioAtualizacao).WithMany().HasForeignKey(a => a.UsuarioAtualizacaoID);
        }
    }
}
