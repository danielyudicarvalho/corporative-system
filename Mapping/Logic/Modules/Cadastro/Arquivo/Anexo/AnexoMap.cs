using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro.Arquivo.Anexo
{
    public class AnexoMap : EntityTypeConfiguration<Domain.Logic.Entities.Cadastro.Arquivo.Anexo>
    {
        public AnexoMap()
        {
            // Primary Key
            HasKey(t => t.AnexoID);

            // Properties
            Property(t => t.NomeArquivo).IsRequired().HasMaxLength(130);
            Property(t => t.NomeTabela).IsRequired().HasMaxLength(100);
            Property(t => t.UsuarioCadastro).IsRequired().HasMaxLength(100);
            Property(t => t.UsuarioAtualizacao).HasMaxLength(100);
            Property(t => t.NomeBanco).HasMaxLength(200);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Table & Column Mappings
            ToTable("Anexo", "dbo");

            //Ignore
            Ignore(t => t.SolicitacaoItem);
            Ignore(t => t.AnexoProcesso);
            Ignore(t => t.SumarioAnexo);
            Ignore(x => x.TipoArmazenamentoArquivoValorID);
        }
    }
}
