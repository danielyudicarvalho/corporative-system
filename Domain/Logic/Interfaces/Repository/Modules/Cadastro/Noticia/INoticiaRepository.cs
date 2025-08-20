using System.Linq;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Noticia
{
    public interface INoticiaRepository : IBaseRepositorio<Entities.Cadastro.Noticia.Noticia>
    {
        Entities.Cadastro.Noticia.Noticia ObterNoticiaPendente(int id);
        IQueryable<Entities.Cadastro.Noticia.Noticia> ObterNoticiasParaApresentacaoPorPerfilID(int perfilId);
    }
}
