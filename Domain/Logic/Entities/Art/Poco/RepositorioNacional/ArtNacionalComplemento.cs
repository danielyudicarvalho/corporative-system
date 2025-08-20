namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Tos;

    public class ArtNacionalComplemento
    {
        public ArtNacionalComplemento(TipoObraServicoArt tipoObraServicoArtComplemento)
        {
            if (!string.IsNullOrEmpty(tipoObraServicoArtComplemento.CodigoCONFEA))
                codigonacional = tipoObraServicoArtComplemento.CodigoCONFEA;
            else
                codigo =tipoObraServicoArtComplemento.TipoObraServicoArtID;

            descricao = tipoObraServicoArtComplemento.Descricao;
        }

        public int codigo { get; set; }
        public string codigonacional { get; set; }
        public string descricao { get; set; }
    }
}