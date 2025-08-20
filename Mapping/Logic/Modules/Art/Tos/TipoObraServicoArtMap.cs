namespace Mapping.Logic.Modules.Art.Tos
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Art.Tos;

    public class TipoObraServicoArtMap : EntityTypeConfiguration<TipoObraServicoArt>
    {
        public TipoObraServicoArtMap()
        {
            HasKey(t => t.TipoObraServicoArtID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(500);
            Property(t => t.CodigoCONFEA).IsOptional().HasMaxLength(20);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.AreaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("TipoObraServicoArt", "dbo");

            HasOptional(t => t.NovoTipoObraServicoArt).WithMany().HasForeignKey(x => x.NovoTipoObraServicoArtID);
            HasRequired(t => t.GrupoArt).WithMany(x=>x.ItensObraServico).HasForeignKey(t => t.GrupoArtID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
            HasOptional(t => t.TipoObraServicoArtPai).WithMany(t => t.TipoObraServicoArtFilhos).HasForeignKey(d => d.TipoObraServicoArtPaiID);
        }
    }
}