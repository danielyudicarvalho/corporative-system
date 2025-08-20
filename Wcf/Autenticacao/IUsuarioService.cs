namespace Wcf.Autenticacao
{
    using DataContract.Autenticacao;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface IUsuarioService
    {
        [OperationContract, WebGet(UriTemplate = "/Autenticar/json?sysKey={sysKey}&cpf={cpf}&senha={senha}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoUsuarioMobile Autenticar(string sysKey, string cpf, string senha);

        [OperationContract, WebInvoke(Method = "POST", UriTemplate = "/AutenticarV2", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoUsuarioMobile AutenticarV2(UsuarioMobile model);
    }
}