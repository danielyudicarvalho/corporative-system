namespace Mapping.Logic.Modules.Indicador.DividaAtiva
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    public class IndicadorDividaAtivaExecutivaAReceberMap : EntityTypeConfiguration<IndicadorDividaAtivaExecutivaAReceber>
    {
        public IndicadorDividaAtivaExecutivaAReceberMap()
        {

            HasKey(x => x.Id);

            ToTable("IndicadorDividaAtivaExecutivaAReceber", "dbo");
        }
    }
}
