namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Tos;
    public class ArtNacionalAtividadeProfissional
    {
        public ArtNacionalAtividadeProfissional(AtividadeArt atividadeArt)
        {
            if (atividadeArt.CodigoCONFEA.HasValue)
                codigonacional = atividadeArt.CodigoCONFEA;
            else
                codigo = atividadeArt.AtividadeArtID;

            descricao = atividadeArt.Descricao;
        }

        public int? codigo { get; set; }
        public int? codigonacional { get; set; }
        public string descricao { get; set; }
    }
}