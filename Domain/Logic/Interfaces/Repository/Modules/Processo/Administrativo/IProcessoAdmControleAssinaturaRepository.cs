using System.Linq;
using Domain.Logic.Entities.Processo.Administrativo;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo
{
    public interface IProcessoAdmControleAssinaturaRepository : IBaseRepositorio<ProcessoAdmControleAssinatura>
    {
        IQueryable<ProcessoAdmControleAssinatura> ObterTodasSolicitacoesPendentesDeAssinaturaPorUsuarioID(int usuarioID);
        ProcessoAdmControleAssinatura ObterSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID);
        bool ExisteSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID);
    }
}
