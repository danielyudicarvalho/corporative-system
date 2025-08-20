namespace Data.Logic.Modules.Indicador.DividaAtiva
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.Indicador.DividaAtiva;
    public class IndicadorDividaAtivaExecutivaAReceberRepository : BaseRepositorio<IndicadorDividaAtivaExecutivaAReceber,ECreaIndicadoresContext>, IIndicadorDividaAtivaExecutivaAReceberRepository
    {
        public IQueryable<IndicadorDividaAtivaExecutivaAReceber> ObterDividasAguardandoProcessamento()
        {
            return ObterSomente(x => x.DataProcessamento == null);
        }
    }
}
