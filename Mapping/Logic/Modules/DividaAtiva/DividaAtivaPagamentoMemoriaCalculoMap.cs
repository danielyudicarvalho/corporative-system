namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaPagamentoMemoriaCalculoMap : EntityTypeConfiguration<DividaAtivaPagamentoMemoriaCalculo>
    {
        public DividaAtivaPagamentoMemoriaCalculoMap()
        {
            HasKey(x => x.DividaAtivaPagamentoMemoriaCalculoID);

            ToTable("DividaAtivaPagamentoMemoriaCalculo", "dbo");

            HasRequired(x => x.Pagamento).WithMany(x => x.MemoriasDeCalculos).HasForeignKey(x => x.DividaAtivaCobrancaPagamentoID);
            HasRequired(x => x.MemoriaCalculo).WithMany().HasForeignKey(x => x.DividaAtivaMemoriaCalculoID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Boleto).WithMany().HasForeignKey(x => x.BoletoID);
        }
    }
}