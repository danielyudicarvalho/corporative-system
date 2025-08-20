namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaCobrancaMemoriaCalculoMap : EntityTypeConfiguration<DividaAtivaCobrancaMemoriaCalculo>
    {
        public DividaAtivaCobrancaMemoriaCalculoMap()
        {
            HasKey(x => x.DividaAtivaCobrancaMemoriaCalculoID);

            ToTable("DividaAtivaCobrancaMemoriaCalculo", "dbo");

            HasRequired(x => x.Cobranca).WithMany(x=>x.MemoriasDeCalculos).HasForeignKey(x => x.DividaAtivaCobrancaID);
            HasRequired(x => x.MemoriaCalculo).WithMany().HasForeignKey(x => x.DividaAtivaMemoriaCalculoID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Anuidade).WithMany().HasForeignKey(x => x.DividaAtivaAnuidadeID);
            HasOptional(x => x.AutoInfracao).WithMany().HasForeignKey(x => x.DividaAtivaAIID);
            HasOptional(x => x.TermoConfissaoRescindido).WithMany().HasForeignKey(x => x.DividaAtivaTCRescindidoID);
        }
    }
}