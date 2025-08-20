using Domain.Logic.Entities.Galera.Financeiro;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IGalera.IFinanceiro;

namespace Repository.Logic.Modules.Galera.Financeiro
{
    public class AnuidadeProfissionalGaleraRepository : RepositorioGenerico<AnuidadeProfissionalGaleraPoco, GaleraInformaticaaContext>, IAnuidadeProfissionalGaleraRepository
    {
    }
}