namespace Mapping.Logic.Modules.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class GeDocPalavraChaveMap : EntityTypeConfiguration<GeDocPalavraChave>
    {
        public GeDocPalavraChaveMap()
        {
            HasKey(x => x.GeDocPalavraChaveID);

            Property(x => x.Descricao).IsRequired().HasMaxLength(50);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("GeDocPalavraChave", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}