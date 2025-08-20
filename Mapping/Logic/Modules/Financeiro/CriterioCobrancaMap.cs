namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class CriterioCobrancaMap : EntityTypeConfiguration<CriterioCobranca>
    {
        public CriterioCobrancaMap()
        {
            // Primary Key
            HasKey(t => t.CriterioCobrancaID);

            Property(t => t.TipoCriterioCobrancaID).IsRequired();
            Property(t => t.CobrancaValorID).IsRequired();
            Property(t => t.AnoReferencia).IsRequired();
            Property(t => t.QuantidadeDiasAVencer).IsRequired();
            Property(t => t.ValorMutavel).IsRequired();
            Property(t => t.PermiteBoletoManual).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();

            // Table & Column Mappings
            ToTable("CriterioCobranca");
            Property(t => t.CriterioCobrancaID).HasColumnName("CriterioCobrancaID");
            Property(t => t.NaturezaFinanceiraID).HasColumnName("NaturezaFinanceiraID");
            Property(t => t.TipoCriterioCobrancaID).HasColumnName("TipoCriterioCobrancaID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.CobrancaValorID).HasColumnName("CobrancaValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Valor).HasColumnName("Valor");
            Property(t => t.ValorComDesconto).HasColumnName("ValorComDesconto");
            Property(t => t.QuantidadeMaximaParcelamento).HasColumnName("QuantidadeMaximaParcelamento");
            Property(t => t.TabelaFaixaReferencia).HasColumnName("TabelaFaixaReferencia");
            Property(t => t.CampoRetornoFaixaReferencia).HasColumnName("CampoRetornoFaixaReferencia");
            Property(t => t.CampoPrimaryKeyFaixaReferencia).HasColumnName("CampoPrimaryKeyFaixaReferencia");
            Property(t => t.AnoReferencia).HasColumnName("AnoReferencia");
            Property(t => t.QuantidadeDiasAVencer).HasColumnName("QuantidadeDiasAVencer");
            Property(t => t.ValorMutavel).HasColumnName("ValorMutavel");
            Property(t => t.PermiteBoletoManual).HasColumnName("PermiteBoletoManual");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships
            HasOptional(x => x.NaturezaFinanceira).WithMany().HasForeignKey(x => x.NaturezaFinanceiraID);
            HasRequired(x => x.TipoCriterioCobranca).WithMany(x => x.CriteriosCobranca).HasForeignKey(x => x.TipoCriterioCobrancaID);
        }
    }
}