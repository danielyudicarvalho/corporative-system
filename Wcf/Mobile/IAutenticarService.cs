namespace Wcf.Mobile
{
    using System.ServiceModel;
    using DataContract.Mobile;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IAutenticarService
    {
        [OperationContract, WebInvoke(UriTemplate = "/Autenticar", Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        Login Autenticar(Login login);
    }
}
