namespace Domain.Logic.Services.Processo.Administrativo
{
    using Architecture;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using Notificacao = Entities.Administracao.Notificacao.Notificacao;

    public class BaseProcessoAdministrativoService : BaseService<ProcessoAdministrativo>, IBaseProcessoAdministrativoService
    {
        protected readonly IProcessoAdministrativoRepository Repository;
        protected readonly IUsuarioRepository _usuarioRepository;
        protected readonly IEnviarEmail _enviarEmail;
        protected readonly INotificacaoService _notificacaoService;
        protected readonly IMensagemPadraoService _mensagemPadraoService;
        protected readonly IConfiguracaoSistemaService configuracaoSistemaService;

        public BaseProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository)
        {
            Repository = repository;
            _usuarioRepository = usuarioRepository;
            _enviarEmail = enviarEmail;
            _notificacaoService = notificacaoService;
            _mensagemPadraoService = mensagemPadraoService;
            this.configuracaoSistemaService = configuracaoSistemaService;
        }

        public ProcessoAdministrativo ObterPorId(int processoAdministrativoID)
        {
            var processoAdministrativo = Repository.ObterPorID(processoAdministrativoID);
            if (processoAdministrativo != null) return processoAdministrativo;

            processoAdministrativo = new ProcessoAdministrativo();
            processoAdministrativo.AdicionarQuebraDeRegra("Processo não encontrado!");
            return processoAdministrativo;
        }

        protected void ValidarUsuarios(ProcessoAdministrativo processo, IList<int> idUsuarios)
        {
            ValidarUsuarios(processo, idUsuarios, false);
        }

        protected void ValidarUsuariosComNivelDeAcesso(ProcessoAdministrativo processo, IList<int> idUsuarios)
        {
            ValidarUsuarios(processo, idUsuarios, true);
        }

        private void ValidarUsuarios(ProcessoAdministrativo processo, IList<int> idUsuarios, bool comNivelDeAcesso)
        {
            if (idUsuarios == null || !idUsuarios.Any())
            {
                processo.AdicionarQuebraDeRegra("Informe ao menos um usuário!");
                return;
            }

            foreach (var usuarioID in idUsuarios)
            {
                var usuario = _usuarioRepository.ObterPorID(usuarioID);

                if (usuario == null)
                    processo.AdicionarQuebraDeRegra("Usuário não encontrado!");
                else
                {
                    usuario.ValidarUsuarioAutenticacao();

                    if (usuario.EhValido && comNivelDeAcesso)
                        processo.VerificaSeUsuarioEstaNoNivelDeAcesso(usuario);

                    if (usuario.EhValido) continue;

                    processo.AdicionarMensagens(usuario.ObterMensagens());
                    processo.EhValido = false;
                }
            }
        }

        protected void EnviarEmail(int processoID, UsuarioLogado usuarioLogado)
        {
            EnviarEmailComNotificacao(ObterPorId(processoID), usuarioLogado);
        }

        protected void EnviarEmailComNotificacao(ProcessoAdministrativo processo, UsuarioLogado usuarioLogado)
        {
            var argumentosEmail = new object[]
            {
                processo.NumeroProtocoloFormatado,
                processo.ObterAcaoUltimoHistorico() +processo.ObterAssuntoEInteressadosParaNotificacao()+ObterLinkParaAcessarProcessoAdm(processo.ProcessoAdministrativoID),
                processo.UsuarioAtualizacao.Nome,
                processo.DataAtualizacao?.ToString("F")
            };
            var tipoMensagemPadrao = ETipoMensagemPadrao.Email_Processo_Administrativo;

            var usuarios = new List<Usuario>();
            foreach (var monitor in processo.MonitoresAtivos)
            {
                var usuario = _usuarioRepository.ObterPorID(monitor.UsuarioID);
                if (usuario == null) continue;

                if (usuario.PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Processo_Administrativo))
                    _enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, "Processo Administrativo");

                usuarios.Add(usuario);
            }

            if (processo.EnviarEmail)
            {
                foreach (var email in processo.Emails)
                {
                    var usuario = _usuarioRepository.ObterUsuarioPorEmail(email.Email);

                    if (usuario == null || usuario.PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Processo_Administrativo))
                        _enviarEmail.EnviarEmailNotificador(email.Email, tipoMensagemPadrao, argumentosEmail, "Processo Administrativo");

                    if (usuarios.Any(u => u.Email == email.Email) || usuario == null) continue;

                    usuarios.Add(usuario);
                }
            }

            GerarNotificacao(processo.NumeroProtocoloFormatado, usuarios, tipoMensagemPadrao, argumentosEmail, usuarioLogado);
        }

        protected void GerarNotificacao(string numeroProtocolo, List<Usuario> usuarios, ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentosEmail, UsuarioLogado usuarioLogado)
        {
            usuarios = usuarios.Where(usuario => usuario.PodeReceberNotificacaoSistema(ETipoConfiguracaoNotificacao.Processo_Administrativo)).ToList();
            if (!usuarios.Any()) return;

            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(tipoMensagemPadrao, argumentosEmail);
            if (!mensagemPadrao.EhValido) return;

            var notificacao = new Notificacao
            {
                Mensagem = mensagemPadrao.MensagemFormatada,
                Titulo = $"Processo Administrativo {numeroProtocolo}",
                Usuarios = usuarios
            };
            _notificacaoService.Inserir(notificacao, usuarioLogado);
        }

        protected string ObterLinkParaAcessarProcessoAdm(int processoAdministrativoID)
        {
            var configuracaoSistema = configuracaoSistemaService.ObterConfiguracaoAtiva();
            var urlProcesso = $"{configuracaoSistema?.EnderecoDaAplicacao}/ProcessoAdministrativo/Visualizar/{processoAdministrativoID}";
            return $"<br><a href=\"{urlProcesso}\">Clique aqui para acessar o processo</a>";
        }
    }
}