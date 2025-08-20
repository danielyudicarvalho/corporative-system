namespace Wcf.Fiscalizacao.Ficha
{
    using System.ServiceModel;
    using System.ServiceModel.Web;
    using DataContract.Fiscalizacao.Ficha;

    [ServiceContract]
    public interface IFichaVisitaMobileLogTransmissaoService
    {
        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/CadastrarLog", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        bool CadastrarLog(FichaVisitaMobileLogTransmissaoMobile fichaVisitaMobileLogTransmissaoMobile);
    }
}
