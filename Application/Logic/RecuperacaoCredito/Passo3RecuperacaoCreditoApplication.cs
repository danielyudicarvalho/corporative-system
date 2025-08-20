namespace Application.Logic.RecuperacaoCredito
{
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using ViewModel.RecuperacaoCredito.Passo3;

    public partial class RecuperacaoCreditoApplication
    {
        public RecuperacaoCreditoPasso3ViewModel ObterParaInformarDadosParcelamento(int recuperacaoCreditoID)
        {
            Entidade = _parcelamentoRecuperacaoCreditoService.ObterParaInformarDadosParcelamento(recuperacaoCreditoID);

            var viewModel = Mapper.Map<RecuperacaoCreditoPasso3ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RecuperacaoCreditoPasso3ViewModel CarregarParcelamento(RecuperacaoCreditoPasso3ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _parcelamentoRecuperacaoCreditoService.CarregarParcelamento(Mapper.Map<RecuperacaoCredito>(viewModel), usuarioLogado);

            viewModel = Mapper.Map<RecuperacaoCreditoPasso3ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RecuperacaoCreditoPasso3ViewModel SalvarDadosPasso3(RecuperacaoCreditoPasso3ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _parcelamentoRecuperacaoCreditoService.SalvarDadosPasso3(Mapper.Map<RecuperacaoCredito>(viewModel), usuarioLogado);

            viewModel = Mapper.Map<RecuperacaoCreditoPasso3ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}