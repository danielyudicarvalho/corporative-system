using Domain.Logic.Entities.Fiscalizacao.Comunicado;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IFiscalizacao.Comunicado;

namespace Repository.Logic.Modules.Fiscalizacao.Comunicado
{
    public class AcaoComunicadoFiscalizacaoRepository : RepositorioGenerico<AcaoComunicadoFiscalizacao, FiscalizacaoContext>, IAcaoComunicadoFiscalizacaoRepository
    {
    }
}
