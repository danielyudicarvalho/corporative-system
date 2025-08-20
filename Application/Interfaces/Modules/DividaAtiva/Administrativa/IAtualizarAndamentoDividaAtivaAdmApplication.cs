namespace Application.Interfaces.Modules.DividaAtiva.Administrativa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using ViewModel.DividaAtiva;

    public interface IAtualizarAndamentoDividaAtivaAdmApplication : IBaseApplication<DividaAtiva>
    {
        AndamentoDividaAtivaViewModel AtualizarAndamento(AndamentoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}