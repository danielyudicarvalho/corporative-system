using Domain.Logic.Entities.Cadastro.Curriculo;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class IdiomaRepository : RepositorioGenerico<Idioma, CadastroContext>, IIdiomaRepository
    {
    }
}
