namespace Wcf.Mobile
{
    using DataContract.Mobile;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IResponsavelObraServico
    {
        [OperationContract, WebInvoke(UriTemplate = "/GetProfissional/{id}", Method = "GET", BodyStyle = WebMessageBodyStyle.Wrapped, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        Responsavel GetProfissional(string id);

        [OperationContract, WebInvoke(UriTemplate = "/GetEmpresa/{id}", Method = "GET", BodyStyle = WebMessageBodyStyle.Wrapped, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        Responsavel GetEmpresa(string id);
    }
}
