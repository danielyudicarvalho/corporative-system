namespace Wcf.EmpresaSistema
{
    using DataContract.EmpresaSistema;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IEmpresaSistemaService
    {
        [OperationContract]

        [WebGet(UriTemplate = "/ObterTotalEmpresas/{sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoEmpresaMobile ObterTotalEmpresas(string sysKey);

        [WebGet(UriTemplate = "/ObterEmpresas/json?sysKey={sysKey}&id={id}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoEmpresaMobile ObterEmpresas(string sysKey, string id);

       // [WebGet(UriTemplate = "/ObterEmpresas/{sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]

        [WebInvoke(UriTemplate = "/ObterEmpresas/{sysKey}", Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoEmpresaConfea ObterTodasEmpresas(string sysKey);
    }
}
