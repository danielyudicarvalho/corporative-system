namespace Mapping.Logic.Modules.Art.Tos
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Art.Tos;
    public class GrupoArtMap : EntityTypeConfiguration<GrupoArt>
    {
        public GrupoArtMap()
        {
            HasKey(t => t.GrupoArtID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(256);
            Property(t => t.CodigoCONFEA).IsOptional().HasMaxLength(20);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.AreaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("GrupoArt", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.GrupoArtPai).WithMany(t => t.GrupoArtFilhas).HasForeignKey(d => d.GrupoArtPaiID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
        }
    }
}