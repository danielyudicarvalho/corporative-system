namespace Application.Interfaces.Modules.Diaria
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria;
    using ViewModel.Diaria.Autorizador;

    public interface IDiariaAutorizadorApplication : IBaseApplication<DiariaAutorizador>
    {
        InserirDiariaAutorizadorViewModel Inserir(InserirDiariaAutorizadorViewModel viewModel, UsuarioLogado usuarioLogado);
        string ObterCargoAutorizadorAtual();
        DiariaAutorizadorViewModel VerificaSeUsuarioLogadoPodeAutorizarDiaria(UsuarioLogado usuarioLogado);
    }
}