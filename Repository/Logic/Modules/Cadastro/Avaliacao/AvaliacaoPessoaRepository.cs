using Domain.Logic.Entities.Cadastro.Avaliacao;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro.Avaliacao;

namespace Repository.Logic.Modules.Cadastro.Avaliacao
{
    public class AvaliacaoPessoaRepository : RepositorioGenerico<AvaliacaoPessoa,CadastroContext> , IAvaliacaoPessoaRepository
    {
    }
}
