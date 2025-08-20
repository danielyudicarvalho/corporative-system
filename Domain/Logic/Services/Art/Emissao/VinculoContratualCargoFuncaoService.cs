namespace Domain.Logic.Services.Art.Emissao
{
    using Entities.Art;
    using Entities.Autenticacao;

    public partial class EmissaoArtService
    {
        public Art InformarVinculoContratualCargoFuncao(int artID, VinculoContratual vinculoContratual, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID, usuarioLogado);
            if (!art.EhValido) return art;

            art.InformarVinculoContratualCargoFuncao(vinculoContratual, usuarioLogado);
            if (!art.EhValido) return art;

            Atualizar(art);
            return art;
        }
    }
}