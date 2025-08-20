using Domain.Logic.Entities.Cadastro.PF;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{

    public class PessoaFisicaRepository : RepositorioGenerico<PessoaFisica, CadastroContext>, IPessoaFisicaRepository
    {
    }
}
