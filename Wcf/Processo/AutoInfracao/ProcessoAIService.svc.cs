namespace Wcf.Processo.AutoInfracao
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Processo.AutoInfracao;
    using Application.ViewModel.Autenticacao.Usuario;
    using Commons.Log;
    using Domain.Logic.Entities.Autenticacao;
    public class ProcessoAIService : IProcessoAIService
    {
        private readonly ILogger logger;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IAtualizarDataPrevisaoTermoInicialProcessoAIApplication app;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };

        public ProcessoAIService(IUsuarioWbsApplication usuarioWbsApp, IAtualizarDataPrevisaoTermoInicialProcessoAIApplication app, ILogger logger)
        {
            this.usuarioWbsApp = usuarioWbsApp;
            this.app = app;
            this.logger = logger;
        }

        public string AtualizarDataPrevisaoTermoInicial(string sysKey)
        {
            var usuarioWbs = ValidarChaveAcessoEUrl(sysKey, "AtualizarDataPrevisaoTermoInicial");
            if (!usuarioWbs.EhValido) return usuarioWbs.ObterMensagensPorExtenso();

            var viewModel = app.AtulizarDataPrevisaoTermoInicialDosProcessos(usuarioLogado);

            return string.Join(",", viewModel.Mensagens);
        }

        private UsuarioWbsViewModel ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);

            if (!retorno.EhValido) logger.Info(retorno.ObterMensagensPorExtenso());

            return retorno;
        }
    }
}
