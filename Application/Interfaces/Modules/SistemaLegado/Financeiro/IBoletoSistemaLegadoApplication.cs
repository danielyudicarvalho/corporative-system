namespace Application.Interfaces.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Galera.Financeiro;

    public interface IBoletoSistemaLegadoApplication : IBaseApplication<BoletoGaleraPoco>
    {
        BoletoGaleraPoco ObterPorNossoNumero(string nossoNumero);
    }
}