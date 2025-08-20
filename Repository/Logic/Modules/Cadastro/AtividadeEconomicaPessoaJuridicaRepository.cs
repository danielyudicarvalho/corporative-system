using Domain.Logic.Entities.Cadastro.PJ;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class AtividadeEconomicaPessoaJuridicaRepository : RepositorioGenerico<AtividadeEconomicaPessoaJuridica, CadastroContext>, IAtividadeEconomicaPessoaJuridicaRepository
    {
    }
}
