using Domain.Logic.Entities.Cadastro.Correios;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro.ICorreios;

namespace Repository.Logic.Modules.Cadastro.Correios
{
    public class ConvenioCorreiosRepository : RepositorioGenerico<ConvenioCorreios,CadastroContext>, IConvenioCorreiosRepository
    {
    }
}
