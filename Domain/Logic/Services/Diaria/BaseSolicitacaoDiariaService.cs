namespace Domain.Logic.Services.Diaria
{
    using Architecture;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using System;
    using System.Linq;
    using static System.DateTime;
    using Notificacao = Entities.Administracao.Notificacao;

    public abstract class BaseSolicitacaoDiariaService : BaseService<DiariaSolicitacao>
    {
        private readonly INotificacaoService _notificacaoService;
        protected new readonly IDiariaSolicitacaoRepository _repository;
        private readonly IMensagemPadraoService _mensagemPadraoService;
        private readonly IEnviarEmail _enviarEmail;

        protected BaseSolicitacaoDiariaService(IDiariaSolicitacaoRepository repository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IEnviarEmail enviarEmail) : base(repository)
        {
            _notificacaoService = notificacaoService;
            _mensagemPadraoService = mensagemPadraoService;
            _enviarEmail = enviarEmail;
            _repository = repository;
        }

        protected DiariaSolicitacao ObterPorGuid(Guid id)
        {
            var solicitacao = _repository.ObterPorGuid(id);
            if (solicitacao != null) return solicitacao;

            solicitacao = new DiariaSolicitacao();
            solicitacao.AdicionarQuebraDeRegra("Solicitação não encontrada!");
            return solicitacao;
        }

        protected void EnviarEmailComNotificacaoBeneficiario(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            EnviarEmailBeneficiario(solicitacao, usuarioLogado);
            GerarNotificacaoBeneficiario(solicitacao, usuarioLogado);
        }

        protected void GerarNotificacaoBeneficiario(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            if (!solicitacao.PessoaFisica.PossuiUsuario() || solicitacao.PessoaFisica.Usuarios.First().UsuarioID == usuarioLogado.UsuarioID) return;

            var argumentosEmail = ObterArgumentosEmail(solicitacao, usuarioLogado);
            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Email_Solicitação_Diária, argumentosEmail);
            if (!mensagemPadrao.EhValido)
            {
                solicitacao.AdicionarQuebrasDeRegra(mensagemPadrao.ObterMensagens());
                return;
            }

            var notificacao = new Notificacao.Notificacao($"Solicitação de Diária {solicitacao.Protocolo.ProtocoloFormatado}", mensagemPadrao.MensagemFormatada, solicitacao.PessoaFisica.Usuarios.First());
            _notificacaoService.Inserir(notificacao, usuarioLogado);
        }

        private void EnviarEmailBeneficiario(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            if (!solicitacao.PessoaFisica.PossuiUsuario() || solicitacao.PessoaFisica.Usuarios.First().UsuarioID == usuarioLogado.UsuarioID) return;

            if (!solicitacao.PessoaFisica.Usuarios.First().PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Diária)) return;

            var argumentosEmail = ObterArgumentosEmail(solicitacao, usuarioLogado);
            var tipoMensagemPadrao = ETipoMensagemPadrao.Email_Solicitação_Diária;

            _enviarEmail.EnviarEmailNotificador(solicitacao.PessoaFisica.Usuarios.First().Email, tipoMensagemPadrao, argumentosEmail, $"Solicitação de Diária {solicitacao.Protocolo.ProtocoloFormatado}");
        }
        private object[] ObterArgumentosEmail(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            return new object[] { solicitacao.ObterMensagemEnviarEmailNotificacao(), usuarioLogado.Nome, Now.ToString("F") };
        }
    }
}