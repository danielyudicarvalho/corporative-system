using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro.Avaliacao;

namespace Repository.Logic.Modules.Cadastro.Avaliacao
{
    public class AvaliacaoRepository : RepositorioGenerico<Domain.Logic.Entities.Cadastro.Avaliacao.Avaliacao,CadastroContext>, IAvaliacaoRepository
    {
    }
}
