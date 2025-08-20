using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;
using Wcf.DataContract.Fiscalizacao.Cadastro;

namespace Wcf.Fiscalizacao.Cadastro
{
    [ServiceContract]
    public interface ICadastroFiscalizacaoService
    {
        [OperationContract]
        [WebGet(UriTemplate = "/ObterMotivos/json?sysKey={sysKey}&tipoID={tipoID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        IEnumerable<MotivoFiscalizacao> ObterMotivos(string sysKey, string tipoID);

        [OperationContract]
        [WebGet(UriTemplate = "/ObterAtividades/json?sysKey={sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        IEnumerable<AtividadeFiscalizada> ObterAtividades(string sysKey);

        [OperationContract]
        [WebGet(UriTemplate = "/ObterFases/json?sysKey={sysKey}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        IEnumerable<FaseExecucaoFiscalizacao> ObterFases(string sysKey);
    }
}
