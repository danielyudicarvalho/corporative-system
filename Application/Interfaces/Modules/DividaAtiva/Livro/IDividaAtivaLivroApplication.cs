namespace Application.Interfaces.Modules.DividaAtiva.Livro
{
    using Architecture;
    using Application.ViewModel.DividaAtiva.Livro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    public interface IDividaAtivaLivroApplication : IBaseApplication<DividaAtivaLivro>
    {
        VisualizarDividaAtivaLivroViewModel ObterParaVisualizar(int id);
        VisualizarDividaAtivaLivroViewModel Finalizar(int id, UsuarioLogado usuarioLogado);
        NovoLivroDividaAtivaViewModel Novo(NovoLivroDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}
