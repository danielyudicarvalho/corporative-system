namespace Application.Interfaces.Modules.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;

    public interface ITituloFinanceiroArtApplication : IBaseApplication<Art>
    {
        void GerarSegundaViaBoleto(Art art, UsuarioLogado usuarioLogado);
        void GerarTituloArtAposteriore(Art art, UsuarioLogado usuarioLogado);
    }
}