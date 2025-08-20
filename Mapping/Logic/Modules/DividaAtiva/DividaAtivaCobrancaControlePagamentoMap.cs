namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaControlePagamentoMap : EntityTypeConfiguration<DividaAtivaCobrancaControlePagamento>
    {
        public DividaAtivaCobrancaControlePagamentoMap()
        {
            HasKey(t => t.DividaAtivaCobrancaControlePagamentoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaCobrancaControlePagamento", "dbo");

            HasRequired(t => t.Cobranca).WithMany(t => t.ControlesDePagamentos).HasForeignKey(t => t.DividaAtivaCobrancaID);
            HasRequired(t => t.Pagamento).WithMany(t => t.ControlesDePagamentos).HasForeignKey(t => t.DividaAtivaCobrancaPagamentoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.MemoriaCalculo).WithMany().HasForeignKey(t => t.DividaAtivaMemoriaCalculoID);
            HasOptional(t => t.MemoriaPagamentoExecucaoFiscal).WithMany().HasForeignKey(t => t.DividaAtivaCobrancaExecFiscMemoriaPagID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}