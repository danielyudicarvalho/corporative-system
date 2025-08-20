namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;

    public partial class EmissaoArtService
    {
        public Art InformarDeclaracaoSubEmpreitada(Art artDeclaracaoSubEmpreitadaTela, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artDeclaracaoSubEmpreitadaTela.ArtID, usuarioLogado);
            if (!art.EhValido) return art;

            art.InformarDeclaracaoSubEmpreitada(artDeclaracaoSubEmpreitadaTela, usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }
    }
}