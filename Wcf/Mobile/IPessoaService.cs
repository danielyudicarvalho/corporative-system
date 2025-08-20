namespace Wcf.Mobile
{
    using DataContract.Mobile;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IPessoaService
    {
        [OperationContract, WebInvoke(UriTemplate = "/GetPessoas/{id}", Method = "GET", BodyStyle = WebMessageBodyStyle.Wrapped, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        Contratante GetPessoas(string id);
    }
}
