namespace Mapping.Logic.Modules.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System.Data.Entity.ModelConfiguration;
    public class DividaAtivaCobrancaExecFiscMemoriaPagMap : EntityTypeConfiguration<DividaAtivaCobrancaExecFiscMemoriaPag>
    {
        public DividaAtivaCobrancaExecFiscMemoriaPagMap()
        {
            HasKey(t => t.DividaAtivaCobrancaExecFiscMemoriaPagID);

            ToTable("DividaAtivaCobrancaExecFiscMemoriaPag", "dbo");

            HasRequired(t => t.ExecucaoFiscal).WithMany(t => t.MemoriasDeCalculoPagamento).HasForeignKey(t => t.DividaAtivaCobrancaExecucaoFiscalID);
            HasRequired(t => t.MemoriaCalculoAcao).WithMany().HasForeignKey(t => t.MemoriaCalculoAcaoID);
            HasRequired(t => t.MemoriaCalculoFinal).WithMany().HasForeignKey(t => t.MemoriaCalculoFinalID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.TermoConfissao).WithMany(x => x.MemoriasPagamentoExecucaoFiscal)
                .HasForeignKey(x => x.DividaAtivaTermoConfissaoID);
        }
    }
}