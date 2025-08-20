using Domain.Logic.Entities.Cadastro.PJ;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class ComponenteEmpresaRepository : RepositorioGenerico<ComponenteEmpresa, CadastroContext>, IComponenteEmpresaRepository
    {
    }
}
