using Domain.Logic.Entities.Cadastro;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro;

namespace Repository.Logic.Modules.Cadastro
{
    public class PerguntaRepository : RepositorioGenerico<Pergunta,CadastroContext>, IPerguntaRepository
    {
    }
}
