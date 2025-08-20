using Domain.Logic.Entities.Financeiro.Boleto;

namespace Repository.Logic.Modules.Financeiro
{
    using Architecture;
    using Commons.Log;
    using Data.Logic.Context;
    using IFinanceiro;
    using System;

    public class BoletoRepository : RepositorioGenerico<Boleto, ECreaContext>, IBoletoRepository
    {
        public long RetornaSequenciaNossoNumero()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<long>("SELECT NEXT VALUE FOR dbo.SequenciaNossoNumero;");
                var task = rawQuery.SingleAsync();
                var nextVal = task.Result;
                return nextVal;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }
    }
}