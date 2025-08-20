using Domain.Logic.Entities.Financeiro;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Financeiro
{
    public class FaixaCriterioCobrancaMap : EntityTypeConfiguration<FaixaCriterioCobranca>
    {
        public FaixaCriterioCobrancaMap()
        {
            // Primary Key
            this.HasKey(t => t.FaixaCriterioCobrancaID);

            this.Property(t => t.CriterioCobrancaID)
                .IsRequired();
            this.Property(t => t.Inicio)
                .IsRequired();
            this.Property(t => t.Valor)
                .IsRequired();
            
            // Table & Column Mappings
            this.ToTable("FaixaCriterioCobranca");
            this.Property(t => t.FaixaCriterioCobrancaID).HasColumnName("FaixaCriterioCobrancaID");
            this.Property(t => t.NaturezaFinanceiraID).HasColumnName("NaturezaFinanceiraID");
            this.Property(t => t.CriterioCobrancaID).HasColumnName("CriterioCobrancaID");
            this.Property(t => t.Inicio).HasColumnName("Inicio");
            this.Property(t => t.Fim).HasColumnName("Fim");
            this.Property(t => t.Valor).HasColumnName("Valor");

            // Relationships
            HasRequired(x => x.CriterioCobranca).WithMany(x => x.Faixas).HasForeignKey(x => x.CriterioCobrancaID);
            HasOptional(x => x.NaturezaFinanceira).WithMany().HasForeignKey(x => x.NaturezaFinanceiraID);
        }
    }
}