namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Entities.Galera.Financeiro;

    public interface IBoletoRetornoSistemaLegadoRepository : IBaseRepositorio<BoletoRetornoGaleraPoco>
    {
        BoletoRetornoGaleraPoco ObterPorNossoNumero(string nossoNumero);
    }
}