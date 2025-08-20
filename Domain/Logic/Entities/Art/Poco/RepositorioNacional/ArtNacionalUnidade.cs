namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    public class ArtNacionalUnidade
    {
        public ArtNacionalUnidade(UnidadeAtividadeArt unidadeAtividadeArt)
        {
            if (unidadeAtividadeArt.CodigoCONFEA.HasValue)
                codigonacional = unidadeAtividadeArt.CodigoCONFEA;
            else
                codigo = unidadeAtividadeArt.UnidadeAtividadeArtID;

            descricao = unidadeAtividadeArt.Descricao;
        }

        public int? codigo { get; set; }
        public int? codigonacional { get; set; }
        public string descricao { get; set; }
    }
}