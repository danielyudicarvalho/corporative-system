namespace Domain.Logic.Interfaces.Service.Modules.Art
{
    using Architecture;
    using Entities.Art;
    using Entities.Autenticacao;

    public interface IArtSubstituicaoService : IBaseService<ArtSubstituicao>
    {
        Art GerarAnaliseDeSubstituicao(Art artSubstituicao, UsuarioLogado usuarioLogado);
        ArtSubstituicao DeferirOuIndeferirSubstituicao(ArtSubstituicao artSubstituicao, UsuarioLogado usuarioLogado);
        ArtSubstituicao ObterParaAnalisar(int artSubstituicaoID, UsuarioLogado usuarioLogado);
        ArtSubstituicao ObterParaVisualizar(int artSubstituicaoID, UsuarioLogado usuarioLogado);
    }
}