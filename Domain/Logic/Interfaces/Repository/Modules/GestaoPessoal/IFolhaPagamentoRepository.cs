using Domain.Logic.Entities.GestaoPessoal;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal
{
    public interface IFolhaPagamentoRepository : IBaseRepositorio<FolhaPagamento>
    {
        bool ExisteFolhaPagamentoComCodigo(int codigo);

        bool ExisteFolhaPagamentoAtivaComCodigo(int codigo);
    }
}
