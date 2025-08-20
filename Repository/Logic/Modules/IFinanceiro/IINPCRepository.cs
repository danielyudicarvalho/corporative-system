using Domain.Logic.Entities.Financeiro;
using Domain.Logic.Interfaces.Repository.Architecture;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace Repository.Logic.Modules.IFinanceiro
{
    public interface IINPCRepository : IBaseRepositorio<INPC>
    {
        IQueryable<INPC> ObterUtlilizandoPredicadoPaginandoDecrescenteAnoMes(Expression<Func<INPC, bool>> where, int startRowIndex, int maximumRows);
    }
}