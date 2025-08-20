using Domain.Logic.Entities.Financeiro;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Repository.Logic.Modules.IFinanceiro
{
    public interface IRemessaRepository : IBaseRepositorio<Remessa>
    {
        int ObterProximoNumero(int grupoParticionamentoID);
    }
}
