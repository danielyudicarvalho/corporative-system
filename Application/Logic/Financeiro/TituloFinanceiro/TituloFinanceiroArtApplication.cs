namespace Application.Logic.Financeiro.TituloFinanceiro
{
    using Architecture;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using Interfaces.Modules.Financeiro;

    public class TituloFinanceiroArtApplication : BaseApplication<Art>, ITituloFinanceiroArtApplication
    {
        private readonly ITituloFinanceiroArtService _service;

        public TituloFinanceiroArtApplication(ITituloFinanceiroArtService service)
        {
            _service = service;
        }

        public void GerarSegundaViaBoleto(Art art, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarSegundaViaBoleto(art, usuarioLogado);
        }

        public void GerarTituloArtAposteriore(Art art, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarTituloArtAposteriore(art, usuarioLogado);
        }
    }
}