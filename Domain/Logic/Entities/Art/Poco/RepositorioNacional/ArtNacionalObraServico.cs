namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Tos;
    public class ArtNacionalObraServico 
    {
        public ArtNacionalObraServico(TipoObraServicoArt tipoObraServicoArt)
        {
            if(!string.IsNullOrEmpty(tipoObraServicoArt.CodigoCONFEA))
                codigonacional = tipoObraServicoArt.CodigoCONFEA;
            else
                codigo = tipoObraServicoArt.TipoObraServicoArtID;
            
            descricao = tipoObraServicoArt.Descricao;
        }

        public int? codigo { get; set; }
        public string codigonacional { get; set; }
        public string descricao { get; set; }
    }
}