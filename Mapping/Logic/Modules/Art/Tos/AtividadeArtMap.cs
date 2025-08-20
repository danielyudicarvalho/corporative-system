namespace Mapping.Logic.Modules.Art.Tos
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Art.Tos;
    public class AtividadeArtMap : EntityTypeConfiguration<AtividadeArt>
    {
        public AtividadeArtMap()
        {
            // Primary Key
            HasKey(t => t.AtividadeArtID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            Property(t => t.Ajuda).IsOptional();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.GrupoAtividadeArtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AtividadeArt", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.NovaAtividadeArt).WithMany().HasForeignKey(t => t.NovaAtividadeArtID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasMany(t => t.TiposArt).WithMany(t => t.AtividadesArt).Map(m =>
            {
                m.ToTable("AtividadeArtTipoArt");
                m.MapRightKey("TipoArtValorID");
                m.MapLeftKey("AtividadeArtID");
            });
        }
    }
}