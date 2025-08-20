namespace Wcf.Administracao.Versao
{
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IVersaoService
    {
        [OperationContract, WebInvoke(Method = "GET", UriTemplate = "/AplicativoPodeSincronizar?versao={versao}&sysKey={sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        bool AplicativoPodeSincronizar(string versao, string sysKey);

        [OperationContract, WebInvoke(Method = "GET", UriTemplate = "/AplicativoPodeTransmitir?versao={versao}&sysKey={sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        bool AplicativoPodeTransmitir(string versao, string sysKey);
    }
}
