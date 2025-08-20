using System.Linq;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo.Classificacao
{
    public interface IClassificacaoProcessoAdmRepository :IBaseRepositorio<ClassificacaoProcessoAdm>
    {
        bool ExisteClassificacaoParaOServico(string descricao, int servicoID);

        IQueryable<ClassificacaoProcessoAdm> ObterClassificacoesPorServicoID(int servicoID);
    }
}
