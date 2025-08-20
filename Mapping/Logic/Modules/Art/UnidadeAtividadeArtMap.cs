namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class UnidadeAtividadeArtMap : EntityTypeConfiguration<UnidadeAtividadeArt>
    {
        public UnidadeAtividadeArtMap()
        {
            HasKey(t => t.UnidadeAtividadeArtID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            Property(t => t.Sigla).IsOptional().HasMaxLength(10);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("UnidadeAtividadeArt", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.NovaUnidadeAtividadeArt).WithMany().HasForeignKey(t => t.NovaUnidadeAtividadeArtID);
            HasMany(t => t.TiposArt).WithMany(t => t.UnidadesArt).Map(m =>
            {
                m.ToTable("UnidadeAtividadeArtTipoArt");
                m.MapRightKey("TipoArtValorID");
                m.MapLeftKey("UnidadeAtividadeArtID");
            });
        }
    }
}