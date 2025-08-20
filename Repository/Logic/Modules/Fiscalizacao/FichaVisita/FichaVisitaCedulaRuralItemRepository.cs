using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IFiscalizacao.FichaVisita;

namespace Repository.Logic.Modules.Fiscalizacao.FichaVisita
{
    public class FichaVisitaCedulaRuralItemRepository : RepositorioGenerico<FichaVisitaCedulaRuralItem, FiscalizacaoContext>, IFichaVisitaCedulaRuralItemRepository
    {
    }
}
