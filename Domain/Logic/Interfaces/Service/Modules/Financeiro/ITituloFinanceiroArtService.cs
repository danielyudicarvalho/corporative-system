namespace Domain.Logic.Interfaces.Service.Modules.Financeiro
{
    using Architecture;
    using Entities.Art;
    using Entities.Autenticacao;
    using Entities.Financeiro;

    public interface ITituloFinanceiroArtService : IBaseService<Titulo>
    {
        Art GerarTitulo(Art art, UsuarioLogado usuarioLogado);
        Art GerarTituloArtAposteriore(Art art, UsuarioLogado usuarioLogado);
        Art GerarTituloCalculandoDiferencaValor(Art art, UsuarioLogado usuarioLogado);
        Art GerarSegundaViaBoleto(Art art, UsuarioLogado usuarioLogado);
        Titulo GerarTituloParaGravarValorArtLegado(Art art, UsuarioLogado usuarioLogado);
    }
}