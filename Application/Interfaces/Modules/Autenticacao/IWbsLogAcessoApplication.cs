namespace Application.Interfaces.Modules.Autenticacao
{
    using Architecture;
    using Application.ViewModel.Autenticacao.Wbs;
    using Domain.Logic.Entities.Autenticacao;
    public interface IWbsLogAcessoApplication : IBaseApplication<WbsLogAcesso>
    {
        WbsLogAcessoViewModel Inserir(WbsLogAcessoViewModel viewModel);
    }
}
