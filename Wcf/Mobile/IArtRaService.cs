namespace Wcf.Mobile
{
    using System.Collections.Generic;
    using System.ServiceModel;
    using DataContract.Mobile.Poco;
    using System.ServiceModel.Web;
    using DataContract.Mobile;

    [ServiceContract]
    public interface IArtRaService
    {
        [OperationContract, WebInvoke(UriTemplate = "/ObterArts/{artra}", Method = "GET", BodyStyle = WebMessageBodyStyle.Wrapped, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        List<ArtRaPoco> GetArts(ArtRa artra);
    }
}
