namespace Mapping.Logic.Modules.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoMap : EntityTypeConfiguration<DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo>
    {
        public DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoMap()
        {
            HasKey(x => x.DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID);

            ToTable("DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo", "dbo");

            HasRequired(x => x.ExecucaoFiscal).WithMany(x => x.MemoriasDeCalculo).HasForeignKey(x => x.DividaAtivaCobrancaExecucaoFiscalID);
            HasRequired(x => x.Certidao).WithMany().HasForeignKey(x => x.DividaAtivaCertidaoID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.MemoriaCalculo).WithMany().HasForeignKey(x => x.DividaAtivaMemoriaCalculoID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}