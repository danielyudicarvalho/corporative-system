using Domain.Logic.Entities.Cadastro.Postagem;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.ICadastro.IPostagem;

namespace Repository.Logic.Modules.Cadastro.Postagem
{
    public class RelatorioPostagemRepository : RepositorioGenerico<RelatorioPostagem,CadastroContext>, IRelatorioPostagemRepository
    {
    }
}
