using Domain.Logic.Entities.Fiscalizacao.Comunicado;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Repository.Logic.Modules.IFiscalizacao.Comunicado
{
    public interface IComunicadoFiscalizacaoRepository : IBaseRepositorio<ComunicadoFiscalizacao>
    {
        bool InserirComunidado(ComunicadoFiscalizacao entidade);
    }
}
