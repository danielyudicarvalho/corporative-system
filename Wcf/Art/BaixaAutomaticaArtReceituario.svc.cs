namespace Wcf.Art
{
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Autenticacao;
    using Architecture;

    public class BaixaAutomaticaArtReceituario : ServicoBase, IBaixaAutomaticaArtReceituario
    {
        private readonly IUsuarioWbsApplication _usuarioWbsApp;
        private readonly IArtApplication _artApp;

        public BaixaAutomaticaArtReceituario(IUsuarioWbsApplication usuarioWbsApp, IArtApplication artApp)
        {
            _usuarioWbsApp = usuarioWbsApp;
            _artApp = artApp;
        }

        public void BaixarART(int artID, string chaveAcesso)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "BaixaAutomaticaArtReceituario", _usuarioWbsApp);
            if (!retorno.EhValido) return;

            _artApp.BaixarArtPorSaldoRA(artID, _usuarioLogado);
        }
    }
}