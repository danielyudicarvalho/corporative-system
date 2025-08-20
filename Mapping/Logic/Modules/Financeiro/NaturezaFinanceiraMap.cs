namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class NaturezaFinanceiraMap : EntityTypeConfiguration<NaturezaFinanceira>
    {
        public NaturezaFinanceiraMap()
        {
            // Primary Key
            HasKey(t => t.NaturezaFinanceiraID);
            Property(t => t.Descricao).IsRequired();
            //this.Property(t => t.NaturezaFinanceiraValorValorId).IsRequired();
            //this.Property(t => t.GrupoParticionamentoID).IsRequired();            
            //this.Property(t => t.ContaFinanceiraValorID).IsRequired();
            Property(t => t.DebitoPlanoContasContabilID).IsRequired();
            Property(t => t.CreditoPlanoContasContabilID).IsRequired();
            Property(t => t.DebitoPlanoContasContabilOrcamentarioID).IsOptional();
            Property(t => t.CreditoPlanoContasContabilOrcamentarioID).IsOptional();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();

            // Table & Column Mappings
            ToTable("NaturezaFinanceira");
            Property(t => t.NaturezaFinanceiraID).HasColumnName("NaturezaFinanceiraID");
            Property(t => t.GrupoParticionamentoID).HasColumnName("GrupoParticionamentoID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.NaturezaFinanceiraValorID).HasColumnName("NaturezaFinanceiraValorID");
            Property(t => t.ContaFinanceiraValorID).HasColumnName("ContaFinanceiraValorID");
            Property(t => t.DebitoPlanoContasContabilID).HasColumnName("DebitoPlanoContasContabilID");
            Property(t => t.CreditoPlanoContasContabilID).HasColumnName("CreditoPlanoContasContabilID");
            Property(t => t.DebitoPlanoContasContabilOrcamentarioID).HasColumnName("DebitoPlanoContasContabilOrcametarioID");
            Property(t => t.CreditoPlanoContasContabilOrcamentarioID).HasColumnName("CreditoPlanoContasContabilOrcamentarioID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");

            // Relationships            
            HasRequired(x => x.DebitoPlanoContasContabil).WithMany().HasForeignKey(x => x.DebitoPlanoContasContabilID);
            HasRequired(x => x.CreditoPlanoContasContabil).WithMany().HasForeignKey(x => x.CreditoPlanoContasContabilID);
            HasOptional(x => x.DebitoPlanoContasContabilOrcamentario).WithMany().HasForeignKey(x => x.DebitoPlanoContasContabilOrcamentarioID);
            HasOptional(x => x.CreditoPlanoContasContabilOrcamentario).WithMany().HasForeignKey(x => x.CreditoPlanoContasContabilOrcamentarioID);
            HasOptional(x => x.GrupoParticionamento).WithMany(x => x.Naturezas).HasForeignKey(x => x.GrupoParticionamentoID);
        }
    }
}