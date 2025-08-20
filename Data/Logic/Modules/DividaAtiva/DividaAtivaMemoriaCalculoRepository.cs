using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;

namespace Data.Logic.Modules.DividaAtiva
{
    using Architecture;
    using Context;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    public class DividaAtivaMemoriaCalculoRepository : BaseRepositorio<DividaAtivaMemoriaCalculo,ECreaContext>, IDividaAtivaMemoriaCalculoRepository
    {
    }
}
