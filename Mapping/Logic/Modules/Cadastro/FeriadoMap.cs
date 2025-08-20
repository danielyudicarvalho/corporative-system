using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro;

namespace Mapping.Logic.Modules.Cadastro
{
    public class FeriadoMap : EntityTypeConfiguration<Feriado>
    {
        public FeriadoMap()
        {
            // Primary Key
            this.HasKey(t => t.FeriadoID);

            this.Property(t => t.Nome)
                .IsRequired()
                .HasMaxLength(100);

            this.Property(t => t.Observacao)
                .HasMaxLength(300);

            // Table & Column Mappings
            this.ToTable("Feriado");
            this.Property(t => t.FeriadoID).HasColumnName("FeriadoID");
            this.Property(t => t.TipoFeriadoValorID).HasColumnName("TipoFeriadoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.Dia).HasColumnName("Dia");
            this.Property(t => t.Mes).HasColumnName("Mes");
            this.Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            this.Property(t => t.Nome).HasColumnName("Nome");
            this.Property(t => t.Observacao).HasColumnName("Observacao");

            // Relationships
           

        }
    }
}
