namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaMemoriaCalculoAcrescimoMap : EntityTypeConfiguration<DividaAtivaMemoriaCalculoAcrescimo>
    {
        public DividaAtivaMemoriaCalculoAcrescimoMap()
        {
            HasKey(x => x.DividaAtivaMemoriaCalculoAcrescimoID);

            ToTable("DividaAtivaMemoriaCalculoAcrescimo", "dbo");

            HasRequired(t => t.MemoriaCalculo).WithMany(x => x.Acrescimos).HasForeignKey(x => x.DividaAtivaMemoriaCalculoID);
            HasRequired(t => t.AcrescimoDecrescimo).WithMany().HasForeignKey(x => x.AcrescimoDecrescimoID);
        }
    }
}