using System.ServiceModel;
using System.ServiceModel.Web;


namespace Wcf.Confea.Api
{
    using DataContract.ConfeaService;
    using System.Threading.Tasks;

    [ServiceContract]
    public interface IConsultaAnuidadeConfeaService
    {
        [OperationContract, WebGet(UriTemplate = "/ConsultaAnuidade?chaveAcesso={chaveAcesso}&rnp={rnp}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaAnuidade> ConsultaAnuidade(string chaveAcesso, string rnp);

        [OperationContract, WebGet(UriTemplate = "/ConsultaAnuidadePorAno?chaveAcesso={chaveAcesso}&rnp={rnp}&ano={ano}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaAnuidade> ConsultaAnuidadePorAno(string chaveAcesso, string rnp, string ano);

        [OperationContract, WebGet(UriTemplate = "/ConsultaAnuidadeQuitadasNoMaximoTresExercicios?chaveAcesso={chaveAcesso}&rnp={rnp}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaAnuidade> ConsultaAnuidadeQuitadasNoMaximoTresExercicios(string chaveAcesso, string rnp);

        [OperationContract, WebGet(UriTemplate = "/ConsultaAnuidadeQuitadaPorAno?chaveAcesso={chaveAcesso}&rnp={rnp}&ano={ano}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaAnuidade> ConsultaAnuidadeQuitadaPorAno(string chaveAcesso, string rnp, string ano);

        [OperationContract, WebGet(UriTemplate = "/ConsultaAnuidadeQuitada?chaveAcesso={chaveAcesso}&rnp={rnp}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaAnuidade> ConsultaAnuidadeQuitada(string chaveAcesso, string rnp);
    }
}
