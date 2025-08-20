using Domain.Logic.Entities.Postagem;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro.IPostagem;

namespace Repository.Logic.Modules.Cadastro.Postagem
{
    public class ControlePostagemAutoInfracaoRepository : RepositorioGenerico<ControlePostagem,CadastroContext>, IControlePostagemAutoInfracaoRepository
    {
    }
}
