using System.Linq;
using Domain.Logic.Entities.Receituario;
using Domain.Logic.Interfaces.Repository.Architecture;
namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario
{
    public interface ILocalDescarteEmbalagemRepository : IBaseRepositorio<LocalDescarteEmbalagem>
    {
        bool ExisteLocal(int localDescarteEmbalagemID);
        IQueryable<LocalDescarteEmbalagem> ObterTodosAtivos();
    }
}
