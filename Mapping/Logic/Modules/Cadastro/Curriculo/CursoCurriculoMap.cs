using Domain.Logic.Entities.Cadastro.Curriculo;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro.Curriculo
{
    public class CursoCurriculoMap : EntityTypeConfiguration<CursoCurriculo>
    {
        public CursoCurriculoMap()
        {
            // Primary Key
            this.HasKey(t => t.CursoCurriculoID);

            // Properties
            this.Property(t => t.CursoCurriculoID).IsRequired();
            this.Property(t => t.CurriculoID).IsRequired();
            this.Property(t => t.Descricao).IsRequired();
            this.Property(t => t.SituacaoValorID).IsRequired();
            this.Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            this.ToTable("CursoCurriculo");
            this.Property(t => t.CursoCurriculoID).HasColumnName("CursoCurriculoID");
            this.Property(t => t.CurriculoID).HasColumnName("CurriculoID");
            this.Property(t => t.Descricao).HasColumnName("Descricao");
            this.Property(t => t.AnoInicio).HasColumnName("AnoInicio");
            this.Property(t => t.AnoTermino).HasColumnName("AnoTermino");
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            // Relationships
            HasRequired(t => t.Curriculo).WithMany(x => x.CursosCurriculo).HasForeignKey(t => t.CurriculoID);
        }
    }
}

