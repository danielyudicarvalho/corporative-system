namespace Wcf.Art
{
    using DataContract.Art;
    using System.Collections.Generic;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IArtService
    {
        [OperationContract, WebGet(UriTemplate = "/ObterTotalArts/{sysKey}/{municipioID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoArtMobile ObterTotalArts(string sysKey, string municipioID);

        [OperationContract, WebGet(UriTemplate = "/ObterArts/{sysKey}/{artJsonSincronizacaoMobileID}/{municipioID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoArtMobile ObterArts(string sysKey, string artJsonSincronizacaoMobileID, string municipioID);

        [OperationContract, WebGet(UriTemplate = "/ObterTotalArtsMultiplaMensal/{sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoArtMobile ObterTotalArtsMultiplaMensal(string sysKey);

        [OperationContract, WebGet(UriTemplate = "/ObterArtsMultiplaMensal/{sysKey}/{artJsonSincronizacaoMobileID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoArtMobile ObterArtsMultiplaMensal(string sysKey, string artJsonSincronizacaoMobileID);

        [OperationContract, WebGet(UriTemplate = "/ObterUnidadesDeMedidas/json?sysKey={sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        IEnumerable<UnidadeMedidaArt> ObterUnidadesDeMedidas(string sysKey);
    }
}