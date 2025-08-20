namespace Wcf.Processo.Administrativo
{
    using System;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.ViewModel.Autenticacao.Usuario;
    using Commons.Log;
    public class ProcessoAdmService : IProcessoAdmService
    {

        private readonly ILogger logger;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IProcessoAdministrativoApplication app;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado (EUsuario.SISTEMA);

        public ProcessoAdmService(ILogger logger, IUsuarioWbsApplication usuarioWbsApp, IProcessoAdministrativoApplication app)
        {
            this.logger = logger;
            this.usuarioWbsApp = usuarioWbsApp;
            this.app = app;
        }


        public string CriarVolume(string sysKey)
        {
            var usuarioWbs = ValidarChaveAcessoEUrl(sysKey, "CriarVolumeProcessoAdm");
            if (!usuarioWbs.EhValido) return usuarioWbs.ObterMensagensPorExtenso();

            app.CirarVolumes(usuarioLogado);

            return $"Criar volume executado em {DateTime.Now}!";
        }

        private UsuarioWbsViewModel ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);

            if (!retorno.EhValido) logger.Info(retorno.ObterMensagensPorExtenso());

            return retorno;
        }
    }
}
