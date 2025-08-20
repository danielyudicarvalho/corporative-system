namespace Domain.Logic.Interfaces.Repository.Modules.Indicador.DividaAtiva
{
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Architecture;
    using System.Linq;

    public interface IIndicadorDividaAtivaExecutivaAReceberRepository :IBaseRepositorio<IndicadorDividaAtivaExecutivaAReceber>
    {
        IQueryable<IndicadorDividaAtivaExecutivaAReceber> ObterDividasAguardandoProcessamento();
    }
}
