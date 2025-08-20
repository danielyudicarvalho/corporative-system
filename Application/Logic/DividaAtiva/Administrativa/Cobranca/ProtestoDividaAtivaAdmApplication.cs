namespace Application.Logic.DividaAtiva.Administrativa
{
    using Application.ViewModel.DividaAtiva.Visualizar;
    using global::AutoMapper;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Domain.Logic.Entities.Autenticacao;
    using static System.DateTime;
    public partial class DividaAtivaAdmApplication 
    {
        public void InformarDataPagamentoCartorio(InformarDataPagamentoCartorioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _protestoDividaAtivaAdmService.InformarDataPagamentoCartorio(viewModel.DividaAtivaID, viewModel.DataPagamentoCartorio ?? MinValue, usuarioLogado);
        }

        public void EnviarParaProtesto(EnviarProcessoParaProtestoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _protestoDividaAtivaAdmService.EnviarParaProtesto(viewModel.DividaAtivaID, viewModel.DataEnvioProtesto ?? MinValue, usuarioLogado);
        }

        public void InformarCartorioEDataProtesto(InformarCartorioDataProtestoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _protestoDividaAtivaAdmService.InformarCartorioEDataProtesto(viewModel.DividaAtivaID, viewModel.DataProtesto ?? MinValue, viewModel.CartorioID ?? 0, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
        }
        public VisualizarDividaAtivaViewModel CancelarProtesto(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _protestoDividaAtivaAdmService.CancelarProtesto(dividaAtivaID, usuarioLogado);
            var viewModel = Mapper.Map<VisualizarDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

    }
}