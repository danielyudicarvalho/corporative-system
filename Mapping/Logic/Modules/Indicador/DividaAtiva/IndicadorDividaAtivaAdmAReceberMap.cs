namespace Mapping.Logic.Modules.Indicador.DividaAtiva
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    public class IndicadorDividaAtivaAdmAReceberMap : EntityTypeConfiguration<IndicadorDividaAtivaAdmAReceber>
    {
        public IndicadorDividaAtivaAdmAReceberMap()
        {
            HasKey(x => x.Id);

            ToTable("IndicadorDividaAtivaAdmAReceber", "dbo");
        }
    }
}
