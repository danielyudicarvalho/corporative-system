using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Mapping.Logic.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeAnoMap : EntityTypeConfiguration<SolicitacaoBaixaAnuidadeAno>
    {
        public SolicitacaoBaixaAnuidadeAnoMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoBaixaAnuidadeAnoID);

            Property(t => t.SolicitacaoBaixaAnuidadeAnoID).IsRequired();
            Property(t => t.SolicitacaoBaixaAnuidadeID).IsRequired();
            Property(t => t.Ano).IsRequired();

            // Table & Column Mappings
            ToTable("SolicitacaoBaixaAnuidadeAno");
            Property(t => t.SolicitacaoBaixaAnuidadeAnoID).HasColumnName("SolicitacaoBaixaAnuidadeAnoID");
            Property(t => t.SolicitacaoBaixaAnuidadeID).HasColumnName("SolicitacaoBaixaAnuidadeID");
            Property(t => t.Ano).HasColumnName("Ano");

            // Relationships
            HasRequired(x => x.SolicitacaoBaixaAnuidade).WithMany(x => x.Anos).HasForeignKey(x => x.SolicitacaoBaixaAnuidadeID);
        }
    }
}