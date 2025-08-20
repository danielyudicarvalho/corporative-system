namespace Application.Logic.Administracao.Notificacao
{
    using Architecture;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao.Notificacao;
    using ViewModel.Administracao.Notificacao;

    public class NotificacaoApplication : BaseApplication<Notificacao>, INotificacaoApplication
    {
        private readonly INotificacaoService _service;

        public NotificacaoApplication(INotificacaoService service)
        {
            _service = service;
        }

        public NotificacaoViewModel Inserir(NotificacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<Notificacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}