namespace Application.Architecture
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Interfaces.Architecture;
    using ViewModel.Base;

    public abstract class BasePaginacaoApplication<V> : IBasePaginacaoApplication<V> where V : BaseViewModel, new()
    {
        protected int QuantidadePorPagina = (int)ELimite.MAXIMO_POR_PAGINA;
        protected abstract void PrepararParametrosDaConsulta(V viewModel, UsuarioLogado usuarioLogado);

        public V ConsultarPaginacao(V viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = viewModel ?? new V();
            viewModel.PaginaAtual = viewModel.PaginaAtual == 0 ? 1 : viewModel.PaginaAtual;
            viewModel.UsuarioLogado = usuarioLogado;
            return viewModel;
        }

        protected V ContarPaginacao(V viewModel)
        {
            viewModel.QtdPaginas = viewModel.QtdItens > QuantidadePorPagina ? viewModel.QtdItens / QuantidadePorPagina : 0;
            if (viewModel.QtdItens % QuantidadePorPagina > 0) viewModel.QtdPaginas++;

            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.InicioPesquisa = viewModel.PaginaAtual > 0 ? (viewModel.PaginaAtual - 1) * QuantidadePorPagina : 0;
            return viewModel;
        }
    }
}