namespace Wcf.Cadastro
{
    using DataContract.Cadastro.Municipio;
    using System.Collections.Generic;
    using System.ServiceModel;
    using System.ServiceModel.Web;

    [ServiceContract]
    public interface ICadastroService
    {
        [OperationContract, WebGet(UriTemplate = "/ObterMunicipios/json?sysKey={sysKey}&ufID={ufID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        IEnumerable<MunicipioMobile> ObterMunicipios(string sysKey, string ufID);

        [OperationContract, WebGet(UriTemplate = "/ObterTotalMunicipios/{sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoMunicipioMobile ObterTotalMunicipios(string sysKey);

        [OperationContract, WebGet(UriTemplate = "/ObterMunicipiosV2/{sysKey}/{id}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        RetornoMunicipioMobile ObterMunicipiosV2(string sysKey, string id);
    }
}