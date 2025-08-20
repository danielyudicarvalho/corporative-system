namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class NivelOperacaoArtMap : EntityTypeConfiguration<NivelOperacaoArt>
    {
        public NivelOperacaoArtMap()
        {
            HasKey(t => t.NivelOperacaoArtID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.CodigoCONFEA).IsOptional();

            ToTable("NivelOperacaoArt", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}