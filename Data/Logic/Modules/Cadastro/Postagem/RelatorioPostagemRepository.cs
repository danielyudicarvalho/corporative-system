using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.Cadastro.Postagem;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Postagem;

namespace Data.Logic.Modules.Cadastro.Postagem
{
    public class RelatorioPostagemRepository : BaseRepositorio<RelatorioPostagem,ECreaContext>, IRelatorioPostagemRepository
    {
    }
}
