namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Entities.Galera.Financeiro;

    public interface IBoletoSistemaLegadoRepository : IBaseRepositorio<BoletoGaleraPoco>
    {
        BoletoGaleraPoco ObterPorNossoNumero(string nossoNumero);
    }
}