using Domain.Logic.Entities.Financeiro;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Financeiro
{
    public class ServicoCriterioCobrancaMap : EntityTypeConfiguration<ServicoCriterioCobranca>
    {
        public ServicoCriterioCobrancaMap()
        {
            // Primary Key
            this.HasKey(t => t.ServicoCriterioCobrancaID);
          
            this.Property(t => t.ServicoID)
                .IsRequired();
            this.Property(t => t.CriterioCobrancaID)
                .IsRequired();            
            this.Property(t => t.PodeGerarSegundaViaBoleto)
                .IsRequired();
            this.Property(t => t.GerarNoDeferimento)
                .IsRequired();

            // Table & Column Mappings
            this.ToTable("ServicoCriterioCobranca");
            this.Property(t => t.ServicoCriterioCobrancaID).HasColumnName("ServicoCriterioCobrancaID");
            this.Property(t => t.ServicoID).HasColumnName("ServicoID");
            this.Property(t => t.CriterioCobrancaID).HasColumnName("CriterioCobrancaID");
                        
            this.Property(t => t.PodeGerarSegundaViaBoleto).HasColumnName("PodeGerarSegundaViaBoleto");
            this.Property(t => t.GerarNoDeferimento).HasColumnName("GerarNoDeferimento");            

            // Relationships
            HasRequired(x => x.Servico).WithMany(x => x.ServicosCriterioCobranca).HasForeignKey(x => x.ServicoID);
            HasRequired(x => x.CriterioCobranca).WithMany(x => x.ServicosCriterioCobranca).HasForeignKey(x => x.CriterioCobrancaID);
        }
    }
}