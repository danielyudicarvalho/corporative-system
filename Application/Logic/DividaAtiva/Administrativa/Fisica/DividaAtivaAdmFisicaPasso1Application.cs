namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public DividaAtivaFisicaPasso1ViewModel ObterParaAlterarPasso1(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarDadosPasso1Ou2(dividaAtivaID);

            var viewModel = Mapper.Map<DividaAtivaFisicaPasso1ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaFisicaPasso1ViewModel Nova(DividaAtivaFisicaPasso1ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Nova(Mapper.Map<Domain.Logic.Entities.DividaAtiva.DividaAtiva>(viewModel), viewModel.NumeroProcesso, viewModel.PessoaID ?? 0, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.DividaAtivaID = Entidade.DividaAtivaID;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaFisicaPasso1ViewModel Alterar(DividaAtivaFisicaPasso1ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarDadosCadastrais(Mapper.Map<Domain.Logic.Entities.DividaAtiva.DividaAtiva>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.DividaAtivaID = Entidade.DividaAtivaID;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}