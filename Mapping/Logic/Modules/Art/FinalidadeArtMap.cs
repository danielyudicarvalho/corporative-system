namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class FinalidadeArtMap : EntityTypeConfiguration<FinalidadeArt>
    {
        public FinalidadeArtMap()
        {
            HasKey(t => t.FinalidadeArtID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("FinalidadeArt", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}