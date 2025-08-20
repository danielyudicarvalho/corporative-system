namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;

    public partial class EmissaoArtService
    {
        public Art InformarEmpresaContratada(Art artEdicao, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artEdicao.ArtID, usuarioLogado);
            if (!art.EhValido) return art;

            art.InformarEmpresaContratada(artEdicao, usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }
    }
}