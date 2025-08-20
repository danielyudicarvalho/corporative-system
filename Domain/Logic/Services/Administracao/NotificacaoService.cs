namespace Domain.Logic.Services.Administracao
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Service.Modules.Administracao;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Administracao;
    using Notificacao = Entities.Administracao.Notificacao.Notificacao;
    public class NotificacaoService : BaseService<Notificacao>, INotificacaoService
    {
        private new readonly INotificacaoRepository _repository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public NotificacaoService(INotificacaoRepository repository, IPerfilRepository perfilRepository, IUsuarioRepository usuarioRepository) : base(repository)
        {
            _repository = repository;
            _perfilRepository = perfilRepository;
            _usuarioRepository = usuarioRepository;
        }

        public Notificacao Inserir(Notificacao notificacao, UsuarioLogado usuarioLogado)
        {
            notificacao.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);
            notificacao.EstadoValido();
            if (!notificacao.EhValido) return notificacao;

            notificacao = ObterUsuariosOuPerfils(notificacao);
            if (!notificacao.EhValido) return notificacao;

            notificacao.EhValido = _repository.Inserir(notificacao);
            notificacao.AdicionarMensagem(notificacao.EhValido ? "Notificação inserida com sucesso!" : "Não foi possível inserir a notificação!", notificacao.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return notificacao;
        }

        public Notificacao Inserir(ETipoConfiguracaoNotificacao tipoConfiguracao, Notificacao notificacao, UsuarioLogado usuarioLogado)
        {
            if (notificacao.Usuarios.All(t => t.PodeReceberNotificacaoSistema(tipoConfiguracao)))
                return Inserir(notificacao, usuarioLogado);

            notificacao.AdicionarMensagem($"Usuário não aceitou receber notificação do tio {tipoConfiguracao.Descricao()} ",ETipoMensagem.INFORMATIVO);
            return notificacao;
        }

        private Notificacao ObterUsuariosOuPerfils(Notificacao notificacao)
        {
            if (notificacao.Usuarios.Any())
            {
                var usuarios = notificacao.Usuarios.Select(u => u.UsuarioID).ToList();
                notificacao.Usuarios.Clear();
                foreach (var usuario in usuarios.Select(usuarioID => _usuarioRepository.ObterPorID(usuarioID)))
                {
                    if (usuario != null)
                    {
                        notificacao.Usuarios.Add(usuario);
                        continue;
                    }

                    notificacao.AdicionarQuebraDeRegra("Não foi possível localizar o usuário!");
                    return notificacao;
                }
            }

            if (!notificacao.Perfis.Any()) return notificacao;

            var perfils = notificacao.Perfis.Select(u => u.PerfilID).ToList();
            notificacao.Perfis.Clear();
            foreach (var perfil in perfils.Select(perfilID => _perfilRepository.ObterPorID(perfilID)))
            {
                if (perfil != null)
                {
                    notificacao.Perfis.Add(perfil);
                    continue;
                }

                notificacao.AdicionarQuebraDeRegra("Não foi possível localizar o perfil!");
                return notificacao;
            }

            return notificacao;
        }
    }
}