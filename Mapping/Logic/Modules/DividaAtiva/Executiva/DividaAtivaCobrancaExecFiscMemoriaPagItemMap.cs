namespace Mapping.Logic.Modules.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaExecFiscMemoriaPagItemMap : EntityTypeConfiguration<DividaAtivaCobrancaExecFiscMemoriaPagItem>
    {
        public DividaAtivaCobrancaExecFiscMemoriaPagItemMap()
        {
            HasKey(t => t.DividaAtivaCobrancaExecFiscMemoriaPagItemID);

            Property(t => t.Justificativa).IsOptional().HasMaxLength(500);
            Property(x => x.TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DividaAtivaCobrancaExecFiscMemoriaPagItem", "dbo");

            HasRequired(t => t.ExecucaoFiscalMemoriaPagamento).WithMany(t => t.Itens).HasForeignKey(t => t.DividaAtivaCobrancaExecFiscMemoriaPagID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.MemoriaCalculoAcompanhamento).WithMany().HasForeignKey(x => x.MemoriaCalculoAcompanhamentoID);
            HasOptional(x => x.Acompanhamento).WithMany(t=>t.ItensMemoriaPagamento).HasForeignKey(x => x.DividaAtivaExecucaoFiscalAcompanhamentoItemID);
            HasOptional(x => x.Motivo).WithMany().HasForeignKey(x => x.ProcessoMotivoID);
        }
    }
}