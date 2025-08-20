namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Architecture;
    using Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IINPCRepository : IBaseRepositorio<INPC>
    {
        IQueryable<INPC> ObterAtivos();
        List<INPC> ObterAtivosPorPeriodo(DateTime dataInicio, DateTime dataFinal);
    }
}