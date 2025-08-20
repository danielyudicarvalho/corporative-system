namespace Mapping.Logic.Modules.Cadastro.Arquivo.Anexo
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    public class SumarioAnexoMap : EntityTypeConfiguration<SumarioAnexo>
    {
        public SumarioAnexoMap()
        {
            // Primary Key
            HasKey(t => t.SumarioAnexoID);

            // Properties
            Property(t => t.AnexoID).IsOptional();
            Property(t => t.NomeArquivo).IsRequired().HasMaxLength(130);
            Property(t => t.NomeTabela).IsRequired().HasMaxLength(100);
            Property(t => t.UsuarioCadastro).IsRequired().HasMaxLength(100);
            Property(t => t.UsuarioAtualizacao).HasMaxLength(100);
            Property(t => t.NomeBanco).HasMaxLength(200);

            Property(t => t.TipoArmazenamentoArquivoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Table & Column Mappings
            ToTable("SumarioAnexo", "dbo");
        
            
        }
    }
}
