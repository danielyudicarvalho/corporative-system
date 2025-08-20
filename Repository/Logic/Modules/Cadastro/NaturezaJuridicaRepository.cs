using Domain.Logic.Entities.Cadastro.PJ;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class NaturezaJuridicaRepository : RepositorioGenerico<NaturezaJuridica, CadastroContext>, INaturezaJuridicaRepository
    {
    }
}
