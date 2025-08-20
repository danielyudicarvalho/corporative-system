namespace Data.Logic.Modules.SistemaLegado.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;

    public class BoletoGaleraRepository : BaseRepositorio<BoletoGaleraPoco, SistemaLegadoContext>, IBoletoSistemaLegadoRepository
    {
        public BoletoGaleraPoco ObterPorNossoNumero(string nossoNumero)
        {
            return Obter(x => x.NossoNumero == nossoNumero);
        }
    }
}