namespace Data.Logic.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;

    public class BoletoRetornoGaleraRepository : BaseRepositorio<BoletoRetornoGaleraPoco, SistemaLegadoContext>, IBoletoRetornoSistemaLegadoRepository
    {
        public BoletoRetornoGaleraPoco ObterPorNossoNumero(string nossoNumero)
        {
            return ObterUltimo(x => x.NossoNumero == nossoNumero);
        }
    }
}