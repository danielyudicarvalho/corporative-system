namespace Application.Interfaces.Modules.Art.ArtSubstituicao
{
    using Architecture;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Art.ArtSubstituicao;

    public interface IArtSubstituicaoApplication : IBaseApplication<ArtSubstituicao>
    {
        Art GerarAnaliseDeSubstituicao(Art artSubstituida, UsuarioLogado usuarioLogado);
        AnaliseArtSubstituicaoViewModel DeferirOuIndeferirSubstituicao(AnaliseArtSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado);
        AnaliseArtSubstituicaoViewModel ObterParaAnalisar(int artSubstituicaoID, UsuarioLogado usuarioLogado);
        ArtSubstituicaoViewModel ObterParaVisualizar(int artSubstituicaoID, UsuarioLogado usuarioLogado);
    }
}