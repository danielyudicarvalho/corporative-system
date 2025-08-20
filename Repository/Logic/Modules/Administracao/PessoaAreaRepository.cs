using Domain.Logic.Entities.Administracao;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAdministracao;

namespace Repository.Logic.Modules.Administracao
{
    public class PessoaAreaRepository : RepositorioGenerico<PessoaArea, AdministracaoContext>, IPessoaAreaRepository
    {
    }
}
