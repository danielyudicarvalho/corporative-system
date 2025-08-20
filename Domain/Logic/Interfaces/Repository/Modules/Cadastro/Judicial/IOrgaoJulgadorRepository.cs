using System.Linq;
using Domain.Logic.Entities.Cadastro.Judicial;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Judicial
{
    public interface IOrgaoJulgadorRepository : IBaseRepositorio<OrgaoJulgador>
    {
        IQueryable<OrgaoJulgador> ObterAtivos();
        bool ExisteAtivoPorDescricao(string descricao);

    }
}
