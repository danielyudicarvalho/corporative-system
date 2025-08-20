using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IFiscalizacao.FichaVisita;

namespace Repository.Logic.Modules.Fiscalizacao.FichaVisita
{
    public class ResponsavelFichaVisitaRepository : RepositorioGenerico<ResponsavelFichaVisita, FiscalizacaoContext>, IResponsavelFichaVisitaRepository
    {
    }
}
