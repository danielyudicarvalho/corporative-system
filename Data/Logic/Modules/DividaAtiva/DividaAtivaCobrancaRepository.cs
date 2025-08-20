using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.DividaAtiva;
using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;

namespace Data.Logic.Modules.DividaAtiva
{
    public class DividaAtivaCobrancaRepository : BaseRepositorio<DividaAtivaCobranca,ECreaContext>, IDividaAtivaCobrancaRepository
    {
    }
}
