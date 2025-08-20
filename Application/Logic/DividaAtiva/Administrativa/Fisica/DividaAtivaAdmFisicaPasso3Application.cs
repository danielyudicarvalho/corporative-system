namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public DividaAtivaFisicaPasso3ViewModel ObterParaInformarDadosPasso3(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);

            var viewModel = Mapper.Map<DividaAtivaFisicaPasso3ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaFisicaPasso3ViewModel SalvarDadosPasso3(DividaAtivaFisicaPasso3ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarDadosPasso3(viewModel.DividaAtivaID, Mapper.Map<DividaAtivaCartaCobranca>(viewModel),viewModel.Valor ?? 0, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}