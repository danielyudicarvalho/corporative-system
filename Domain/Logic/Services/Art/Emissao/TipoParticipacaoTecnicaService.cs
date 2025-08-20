namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;

    public partial class EmissaoArtService
    {
        public Art InformarTipoParticipacaoTecnicaObraServico(Art artTipoParticipacaoTecnica, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artTipoParticipacaoTecnica.ArtID, usuarioLogado);
            if (!art.EhValido) return art;

            artTipoParticipacaoTecnica.ArtVinculada = !string.IsNullOrWhiteSpace(artTipoParticipacaoTecnica.NumeroArtVinculada) ? _repository.ObterPorNumero(artTipoParticipacaoTecnica.NumeroArtVinculada) : null;
            art.InformarTipoParticipacaoTecnicaObraServico(artTipoParticipacaoTecnica, usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }
    }
}