namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public DividaAtivaFisicaPasso7ViewModel ObterParaInformarPagamento(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarPagamento(dividaAtivaID);

            var viewModel = Mapper.Map<DividaAtivaFisicaPasso7ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaFisicaPasso7ViewModel InformarPagamento(DividaAtivaFisicaPasso7ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarPagamento(viewModel.DividaAtivaID, viewModel.EstaEmPagamento, viewModel.NossoNumero, viewModel.TipoCobranca ?? 0, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            if (!viewModel.EhValido) viewModel.Tipos = Mapper.Map<DividaAtivaFisicaPasso7ViewModel>(Entidade)?.Tipos;

            return viewModel;
        }
    }
}