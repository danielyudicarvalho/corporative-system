namespace Mapping.Logic.Modules.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class GeDocPalavraMap : EntityTypeConfiguration<GeDocPalavra>
    {
        public GeDocPalavraMap()
        {
            HasKey(x => x.GeDocPalavraID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("GeDocPalavra", "dbo");

            HasRequired(x => x.Documento).WithMany(t => t.Palavras).HasForeignKey(x => x.GeDocID);
            HasRequired(x => x.PalavraChave).WithMany(t => t.Palavras).HasForeignKey(x => x.GeDocPalavraChaveID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}