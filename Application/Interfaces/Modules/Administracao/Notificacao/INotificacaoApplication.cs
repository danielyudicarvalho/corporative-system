namespace Application.Interfaces.Modules.Administracao.Notificacao
{
    using Architecture;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Administracao.Notificacao;

    public interface INotificacaoApplication : IBaseApplication<Notificacao>
    {
        NotificacaoViewModel Inserir(NotificacaoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}