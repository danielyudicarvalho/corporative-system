namespace Application.Interfaces.Modules.Art
{
    using Architecture;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Art;
    using ViewModel.Art.Multipla;

    public interface IContratanteArtApplication : IBaseApplication<ContratanteArt>
    {
        ContratanteArtViewModel ObterContratantePorArt(int artID);
        bool ExisteContratantePorProfissional(string cpfCnpj, UsuarioLogado usuarioLogado);
        ContratanteArtMultiplaViewModel ObterUltimoContratantePorProfissional(string cpfCnpj, UsuarioLogado usuarioLogado);
        ContratanteArtViewModel ObterUltimoContratante(string cpfCnpj, UsuarioLogado usuarioLogado);
    }
}