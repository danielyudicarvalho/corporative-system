namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Tos;
    public class ArtNacionalNivelatuacao
    {

        public ArtNacionalNivelatuacao(NivelOperacaoArt nivel)
        {
            descricao = nivel.Descricao;
            codigonacional = nivel.CodigoCONFEA ?? 0;
        }

        public ArtNacionalNivelatuacao(GrupoArt grupoArt)
        {
            codigo = grupoArt.GrupoArtID;
            descricao = grupoArt.Descricao;
        }

        public int? codigo { get; set; }
        public int? codigonacional { get; set; }
        public string descricao { get; set; }
    }
}