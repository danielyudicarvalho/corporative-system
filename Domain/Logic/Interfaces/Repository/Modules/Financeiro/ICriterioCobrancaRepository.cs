namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Architecture;
    using ConstantTypes.Financeiro;
    using Entities.Financeiro;

    public interface ICriterioCobrancaRepository : IBaseRepositorio<CriterioCobranca>
    {
        CriterioCobranca ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca tipoCriterioCobranca, int exercicio);
        CriterioCobranca ObterCriterioAtivoPorTipoCriterioIDEExercicio(int tipoCriterioCobrancaID, int exercicio);
        CriterioCobranca ObterCriterioArtTaxaMinimaAtual();
        CriterioCobranca ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(string tabela, string campoRetorno, string campoPK, long valorPK);
    }
}