namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaMemoriaCalculoMap : EntityTypeConfiguration<DividaAtivaMemoriaCalculo>
    {
        public DividaAtivaMemoriaCalculoMap()
        {
            HasKey(t => t.DividaAtivaMemoriaCalculoID);

            Property(t => t.Calculo).IsRequired();

            ToTable("DividaAtivaMemoriaCalculo", "dbo");
            
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(t => t.TipoCriterioCobranca).WithMany().HasForeignKey(t => t.TipoCriterioCobrancaID);

            Ignore(x => x.DividaAtiva);

        }
    }
}