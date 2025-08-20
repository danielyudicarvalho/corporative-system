using System.ServiceModel.Web;

namespace Wcf.ConsultaPublica
{
    using System.ServiceModel;
    using DataContract.ConsultaPublica.Certidao;

    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IConsultaCertidao" in both code and config file together.
    [ServiceContract]
    public interface IConsultaCertidao
    {
        [OperationContract, WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "json?sysKey={sysKey}&id={id}")]
        CertidaoPoco Obter(string sysKey, string id);
    }
}
