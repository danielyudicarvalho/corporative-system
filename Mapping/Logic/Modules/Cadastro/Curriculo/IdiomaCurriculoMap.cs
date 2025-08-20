using Domain.Logic.Entities.Cadastro.Curriculo;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Cadastro.Curriculo
{
    public class IdiomaCurriculoMap : EntityTypeConfiguration<IdiomaCurriculo>
    {
        public IdiomaCurriculoMap()
        {
            // Primary Key
            this.HasKey(t => t.IdiomaCurriculoID);

            // Properties
            this.Property(t => t.IdiomaCurriculoID).IsRequired();
            this.Property(t => t.CurriculoID).IsRequired();
            this.Property(t => t.IdiomaID).IsRequired();
            this.Property(t => t.NivelValorID).IsRequired();
            this.Property(t => t.SituacaoValorID).IsRequired();
            this.Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            this.ToTable("IdiomaCurriculo");
            this.Property(t => t.IdiomaCurriculoID).HasColumnName("IdiomaCurriculoID");
            this.Property(t => t.CurriculoID).HasColumnName("CurriculoID");
            this.Property(t => t.IdiomaID).HasColumnName("IdiomaID");
            this.Property(t => t.NivelValorID).HasColumnName("NivelValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            // Relationships
            HasRequired(t => t.Curriculo).WithMany(x => x.IdiomasCurriculo).HasForeignKey(t => t.CurriculoID);
            HasRequired(t => t.Idioma).WithMany().HasForeignKey(t => t.IdiomaID);
        }
    }
}

