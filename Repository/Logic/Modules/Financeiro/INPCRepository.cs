namespace Repository.Logic.Modules.Financeiro
{
    using Commons.Log;
    using Domain.Logic.Entities.Financeiro;
    using Architecture;
    using IFinanceiro;
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Data.Entity;
    using Data.Logic.Context;
    using LinqKit;

    public class INPCRepository : RepositorioGenerico<INPC, ECreaContext>, IINPCRepository
    {
        public IQueryable<INPC> ObterUtlilizandoPredicadoPaginandoDecrescenteAnoMes(Expression<Func<INPC, bool>> where, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderByDescending(x => x.AnoReferencia).ThenByDescending(x => x.MesReferencia).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                throw ex;
            }
        }
    }
}