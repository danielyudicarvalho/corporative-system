using Domain.Logic.Entities.Cadastro.Curriculo;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro.Curriculo
{
    public class UrlCurriculoMap : EntityTypeConfiguration<UrlCurriculo>
    {
        public UrlCurriculoMap()
        {
            // Primary Key
            this.HasKey(t => t.UrlCurriculoID);

            // Properties
            this.Property(t => t.UrlCurriculoID).IsRequired();
            this.Property(t => t.CurriculoID).IsRequired();
            this.Property(t => t.Url).IsRequired().HasMaxLength(200);
            this.Property(t => t.SituacaoValorID).IsRequired();
            this.Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            this.ToTable("UrlCurriculo");
            this.Property(t => t.UrlCurriculoID).HasColumnName("UrlCurriculoID");
            this.Property(t => t.CurriculoID).HasColumnName("CurriculoID");
            this.Property(t => t.Url).HasColumnName("Url");
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            // Relationships
            HasRequired(t => t.Curriculo).WithMany(x => x.UrlsCurriculo).HasForeignKey(t => t.CurriculoID);
        }
    }
}

