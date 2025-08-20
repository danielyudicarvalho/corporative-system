using Domain.Logic.Entities.Cadastro.Correios;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Correios
{
    public interface IConvenioCorreiosRepository : IBaseRepositorio<ConvenioCorreios>
    {
        ConvenioCorreios ObterConvenioAtivo();
    }
}
