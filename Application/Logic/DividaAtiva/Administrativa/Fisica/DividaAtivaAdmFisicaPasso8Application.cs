namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Visualizar;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public VisualizarDividaAtivaViewModel ObterParaVisualizarPasso8(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);

            var viewModel = Mapper.Map<VisualizarDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDividaAtivaViewModel SalvarPasso8(VisualizarDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarPasso8(viewModel.DividaAtivaID, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}