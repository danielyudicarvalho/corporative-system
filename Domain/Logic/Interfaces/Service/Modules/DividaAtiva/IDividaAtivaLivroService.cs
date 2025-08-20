namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Architecture;
    public interface IDividaAtivaLivroService : IBaseService<DividaAtivaLivro>
    {
        DividaAtivaLivro Novo(int exercicio, UsuarioLogado usuarioLogado);
        DividaAtivaLivro Finalizar(int dividaAtivaLivroID, UsuarioLogado usuarioLogado);
    }
}
