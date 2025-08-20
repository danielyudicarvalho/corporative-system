namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;

    public partial class EmissaoArtService
    {
        public Art InformarDadosContratante(ContratanteArt contratante, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(contratante.ArtID, usuarioLogado);
            if (!art.EhValido) return art;

            art.InformarDadosContratante(contratante, usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }
    }
}