namespace Repository.Logic.Modules.Financeiro
{
    using Architecture;
    using Data.Logic.Context;
    using Domain.Logic.Entities.Financeiro;
    using IFinanceiro;

    public class NaturezaFinanceiraRepository : RepositorioGenerico<NaturezaFinanceira, ECreaContext>, INaturezaFinanceiraRepository
    {
    }
}