namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ArquivoRetornoMap : EntityTypeConfiguration<ArquivoRetornoCaixa>
    {
        public ArquivoRetornoMap()
        {
            HasKey(t => t.ArquivoRetornoID);

            Property(t => t.TipoValorID).IsRequired().HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NomeArquivo).IsRequired().HasMaxLength(100);

            ToTable("ArquivoRetorno", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}