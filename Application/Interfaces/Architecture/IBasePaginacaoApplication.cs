namespace Application.Interfaces.Architecture
{
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Base;

    public interface IBasePaginacaoApplication<V> where V : BaseViewModel
    {
        V ConsultarPaginacao(V viewModel, UsuarioLogado usuarioLogado);
    }
}
