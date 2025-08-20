namespace Application.Logic.DividaAtiva.Executiva
{
    using System.Collections.Generic;
    using Architecture;
    using Application.Interfaces.Modules.DividaAtiva.Executiva;
    using Application.ViewModel.DividaAtiva.Executiva.Acompanhamento;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    public class ExecucaoFiscalAcompanhamentoTipoApplication : BaseApplication<ExecucaoFiscalAcompanhamentoTipo>, IExecucaoFiscalAcompanhamentoTipoApplication
    {
        private IExecucaoFiscalAcompanhamentoTipoRepository repository;

        public ExecucaoFiscalAcompanhamentoTipoApplication(IExecucaoFiscalAcompanhamentoTipoRepository repository)
        {
            this.repository = repository;
        }

        public IList<ExecucaoFiscalAcompanhamentoTipoViewModel> ObterAtivasPorTipo(ETipoAcompanhamentoAcaoExecucaoFiscal tipo)
        {
            return Mapper.Map<List<ExecucaoFiscalAcompanhamentoTipoViewModel>>(repository.ObterAtivosPorTipo(tipo));
        }
    }
}
