using Domain.Logic.Entities.Financeiro;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Repository.Logic.Modules.IFinanceiro
{
    public interface ICriterioCobrancaRepository : IBaseRepositorio<CriterioCobranca>
    {
        CriterioCobranca ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(string tabela, string campoRetorno, string campoPK, long valorPK);
    }
}