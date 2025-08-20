namespace Data.Logic.Modules.GestaoPessoal
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.Entities.Poco.GestaoPessoal;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class RamalGestaoPessoalRepository : BaseRepositorio<RamalGestaoPessoal, ECreaContext>, IRamalGestaoPessoalRepository
    {
        public List<RamalGestaoPessoal> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.Database.SqlQuery<RamalGestaoPessoal>(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<RamalGestaoPessoal>();
            }
        }
    }
}