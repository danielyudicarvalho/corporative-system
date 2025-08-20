namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public DividaAtivaFisicaPasso4ViewModel ObterParaInformarDadosPasso4(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);

            var viewModel = Mapper.Map<DividaAtivaFisicaPasso4ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaFisicaPasso4ViewModel SalvarDadosPasso4(DividaAtivaFisicaPasso4ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarDadosPasso4(viewModel.DividaAtivaID, Mapper.Map<DividaAtivaCertidao>(viewModel),viewModel.Valor ?? 0,usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}