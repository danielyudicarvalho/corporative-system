namespace Application.Logic.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Executiva.MemoriaCalculoPagamento;

    public partial class DividaAtivaCobrancaExecucaoFiscalApplication
    {
        public GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel ObterParaGerarMemoriaCalculoPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaGerarMemoriaCalculoPagamento(dividaAtivaCobrancaExecucaoFiscalID, usuarioLogado);

            var viewModel = Mapper.Map<GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel GerarMemoriaCalculoPagamento(GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarMemoriaCalculoPagamento(Mapper.Map<DividaAtivaCobrancaExecFiscMemoriaPag>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public void CancelarPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarPagamento(dividaAtivaCobrancaExecucaoFiscalID, usuarioLogado);
        }
    }
}