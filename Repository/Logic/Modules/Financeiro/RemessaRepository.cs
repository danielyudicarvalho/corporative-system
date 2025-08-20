namespace Repository.Logic.Modules.Financeiro
{
    using Architecture;
    using Commons.Log;
    using Data.Logic.Context;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using IFinanceiro;
    using System;

    public class RemessaRepository : RepositorioGenerico<Remessa, ECreaContext>, IRemessaRepository
    {
        public int ObterProximoNumero(int grupoParticionamentoID)
        {
            switch ((EGrupoParticionamento)grupoParticionamentoID)
            {
                case EGrupoParticionamento.CREA___MS:
                    return ObterSequenciaRemessaReceitas();
                case EGrupoParticionamento.CONFEA__CREA___MS_Anuidade:
                    return ObterSequenciaRemessaAnuidade();
                case EGrupoParticionamento.CONFEA__MUTUA___MS__MUTUA___DF__CREA___MS:
                    return ObterSequenciaRemessaArt();
                case EGrupoParticionamento.CONFEA__CREA___MS_Taxas:
                    return ObterSequenciaRemessaTaxas();
                default:
                    return 0;
            }
        }

        private int ObterSequenciaRemessaAnuidade()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<int>("SELECT NEXT VALUE FOR dbo.SequenciaRemessaAnuidade;");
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
        private int ObterSequenciaRemessaArt()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<int>("SELECT NEXT VALUE FOR dbo.SequenciaRemessaArt;");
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
        private int ObterSequenciaRemessaTaxas()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<int>("SELECT NEXT VALUE FOR dbo.SequenciaRemessaTaxas;");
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
        private int ObterSequenciaRemessaReceitas()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<int>("SELECT NEXT VALUE FOR dbo.SequenciaRemessaReceitas;");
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