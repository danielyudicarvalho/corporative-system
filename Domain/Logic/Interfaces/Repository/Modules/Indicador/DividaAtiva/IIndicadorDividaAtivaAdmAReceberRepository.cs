namespace Domain.Logic.Interfaces.Repository.Modules.Indicador.DividaAtiva
{
    using System.Linq;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Architecture;
    public interface IIndicadorDividaAtivaAdmAReceberRepository : IBaseRepositorio<IndicadorDividaAtivaAdmAReceber>
    {
        IQueryable<IndicadorDividaAtivaAdmAReceber> ObterProcessosQueAguardandoProcessamento();
    }
}
