using System.Linq;
using Domain.Logic.Entities.Processo.Administrativo.Postagem;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo
{
    public interface IProcessoAdmPostagemRepository : IBaseRepositorio<ProcessoAdmPostagem>
    {
        IQueryable<ProcessoAdmPostagem> ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(int areaID, int? usuarioCadastroID = null);
    }
}
