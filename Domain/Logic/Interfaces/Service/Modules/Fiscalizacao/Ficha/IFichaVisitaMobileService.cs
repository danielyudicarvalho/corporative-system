using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha
{
    public interface IFichaVisitaMobileService : IBaseService<FichaVisita>
    {
        bool InserirFicha(FichaVisita fichaVisita);
    }
}
