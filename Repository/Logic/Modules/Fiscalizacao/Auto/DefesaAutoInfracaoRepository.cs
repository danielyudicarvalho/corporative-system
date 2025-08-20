using Domain.Logic.Entities.Fiscalizacao.Auto;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IFiscalizacao.Auto;

namespace Repository.Logic.Modules.Fiscalizacao.Auto
{
    public class DefesaAutoInfracaoRepository : RepositorioGenerico<DefesaAutoInfracao,FiscalizacaoContext>, IDefesaAutoInfracaoRepository
    {
    }
}
