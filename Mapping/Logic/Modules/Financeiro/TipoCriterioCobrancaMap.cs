using Domain.Logic.Entities.Financeiro;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Financeiro
{
    public class TipoCriterioCobrancaMap : EntityTypeConfiguration<TipoCriterioCobranca>
    {
        public TipoCriterioCobrancaMap()
        {
            // Primary Key
            HasKey(t => t.TipoCriterioCobrancaID);

            Property(t => t.Descricao)
                .IsRequired();
            Property(t => t.TipoPessoaValorID)
                .IsRequired();

            // Table & Column Mappings
            ToTable("TipoCriterioCobranca");
            Property(t => t.TipoCriterioCobrancaID).HasColumnName("TipoCriterioCobrancaID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.TipoPessoaValorID).HasColumnName("TipoPessoaValorID");
            Property(t => t.TipoFormacaoCriterioValorID).HasColumnName("TipoFormacaoCriterioValorID");

            // Relationships            
        }
    }
}