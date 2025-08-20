using System.Linq;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro
{
    public interface IFaseExecucaoFiscalizacaoRepository : IBaseRepositorio<FaseExecucaoFiscalizacao>
    {
        IQueryable<FaseExecucaoFiscalizacao> ObterAtivos();
    }
}
