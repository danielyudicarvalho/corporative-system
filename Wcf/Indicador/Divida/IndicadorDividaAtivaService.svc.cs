namespace Wcf.Indicador.Divida
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Indicador.DividaAtiva;
    using Application.ViewModel.Autenticacao.Usuario;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    public class IndicadorDividaAtivaService : IIndicadorDividaAtivaService
    {
        private readonly ILogger logger;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IIndicadorDividaAtivaAdmAReceberApplication indicadorApp;
        private readonly IIndicadorDividaAtivaExecutivaAReceberApplication indicadorExecutivaApp;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado(EUsuario.SISTEMA);

        public IndicadorDividaAtivaService(ILogger logger, IUsuarioWbsApplication usuarioWbsApp, IIndicadorDividaAtivaAdmAReceberApplication indicadorApp, IIndicadorDividaAtivaExecutivaAReceberApplication indicadorExecutivaApp)
        {
            this.logger = logger;
            this.usuarioWbsApp = usuarioWbsApp;
            this.indicadorApp = indicadorApp;
            this.indicadorExecutivaApp = indicadorExecutivaApp;
        }

        public string Processar(string sysKey)
        {
            var usuarioWbs = ValidarChaveAcessoEUrl(sysKey, "Indicador/Divida/IndicadorDividaAtivaService.svc/Processar");
            if (!usuarioWbs.EhValido) return usuarioWbs.ObterMensagensPorExtenso();

            var msg = indicadorApp.Processar(usuarioLogado);

            msg += indicadorExecutivaApp.Processar(usuarioLogado);

            return msg;
        }

        private UsuarioWbsViewModel ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);

            if (!retorno.EhValido) logger.Info(retorno.ObterMensagensPorExtenso());

            return retorno;
        }
    }
}
