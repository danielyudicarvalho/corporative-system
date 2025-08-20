namespace Domain.Logic.Interfaces.Repository.Modules.DividaAtiva
{
    using System.Linq;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using Architecture;
    public interface IExecucaoFiscalAcompanhamentoTipoRepository : IBaseRepositorio<ExecucaoFiscalAcompanhamentoTipo>
    {
        IQueryable<ExecucaoFiscalAcompanhamentoTipo> ObterAtivosPorTipo(ETipoAcompanhamentoAcaoExecucaoFiscal tipo);
    }
}
