namespace Application.Logic.RecuperacaoCredito
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using global::AutoMapper;
    using ViewModel.RecuperacaoCredito.Passo4;

    public partial class RecuperacaoCreditoApplication
    {
        public RecuperacaoCreditoPasso4ViewModel ObterParaInformarAssinadores(int recuperacaoCreditoID)
        {
            Entidade = _service.ObterPorIDValidandoPasso(recuperacaoCreditoID, EPassoRecuperacaoCredito.Passo_4________Assinatura);

            var viewModel = Mapper.Map<RecuperacaoCreditoPasso4ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RecuperacaoCreditoPasso4ViewModel SalvarDadosPasso4(RecuperacaoCreditoPasso4ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarPasso4(Mapper.Map<RecuperacaoCredito>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}