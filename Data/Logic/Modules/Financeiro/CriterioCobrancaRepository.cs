namespace Data.Logic.Modules.Financeiro
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class CriterioCobrancaRepository : BaseRepositorio<CriterioCobranca, ECreaContext>, ICriterioCobrancaRepository
    {
        public CriterioCobranca ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca tipoCriterioCobranca, int exercicio)
        {
            return ObterUltimo(x => x.TipoCriterioCobrancaID == (int)tipoCriterioCobranca && x.AnoReferencia == exercicio && x.SituacaoValorID == ESituacao.ATIVO);
        }

        public CriterioCobranca ObterCriterioArtTaxaMinimaAtual()
        {
            return Obter(x => x.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.ART_Taxa_Mínima && x.AnoReferencia == Today.Year && x.SituacaoValorID == ESituacao.ATIVO);
        }

        public CriterioCobranca ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(string tabela, string campoRetorno, string campoPK, long valorPK)
        {
            var criterio = new CriterioCobranca();

            try
            {
                var sql = "SELECT " + campoRetorno + " FROM dbo." + tabela + " WHERE " + campoPK + " = " + valorPK;
                criterio.Valor = context.Database.SqlQuery<decimal>(sql).First();
            }
            catch (Exception ex)
            {
                criterio.AdicionarQuebraDeRegra("Erro ao consultar o valor!");
                new NLogLogger().Error(ex);
            }

            return criterio;
        }

        public CriterioCobranca ObterCriterioAtivoPorTipoCriterioIDEExercicio(int tipoCriterioCobrancaID, int exercicio)
        {
            return ObterUltimo(x => x.TipoCriterioCobrancaID == tipoCriterioCobrancaID && x.AnoReferencia == exercicio && x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}