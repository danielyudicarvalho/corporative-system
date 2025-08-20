namespace Repository.Logic.Modules.Financeiro
{
    using System;
    using System.Linq;
    using Commons.Log;
    using Architecture;
    using Data.Logic.Context;
    using Domain.Logic.Entities.Financeiro;
    using IFinanceiro;
    public class CriterioCobrancaRepository : RepositorioGenerico<CriterioCobranca, ECreaContext>, ICriterioCobrancaRepository
    {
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
                criterio.AdicionarQuebraDeRegra("Erro ao Consultar o valor!");
                new NLogLogger().Error(ex);
            }

            return criterio;
        }
    }
}