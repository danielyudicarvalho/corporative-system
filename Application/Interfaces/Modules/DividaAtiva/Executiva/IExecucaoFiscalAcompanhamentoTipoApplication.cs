namespace Application.Interfaces.Modules.DividaAtiva.Executiva
{
    using Architecture;
    using System.Collections.Generic;
    using Application.ViewModel.DividaAtiva.Executiva.Acompanhamento;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    public interface IExecucaoFiscalAcompanhamentoTipoApplication : IBaseApplication<ExecucaoFiscalAcompanhamentoTipo>
    {
        IList<ExecucaoFiscalAcompanhamentoTipoViewModel> ObterAtivasPorTipo(ETipoAcompanhamentoAcaoExecucaoFiscal tipo);
    }
}
