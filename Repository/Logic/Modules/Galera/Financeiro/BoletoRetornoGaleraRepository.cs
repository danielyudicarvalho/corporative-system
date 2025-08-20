namespace Repository.Logic.Modules.Galera.Financeiro
{
    using Domain.Logic.Entities.Galera.Financeiro;
    using Architecture;
    using Context;
    using IGalera.IFinanceiro;

    public class BoletoRetornoGaleraRepository : RepositorioGenerico<BoletoRetornoGaleraPoco, GaleraInformaticaaContext>, IBoletoRetornoGaleraRepository
    {
    }
}