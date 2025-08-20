namespace Wcf.Confea.Api
{
    using System.ServiceModel;
    using System.ServiceModel.Web;
    using DataContract.ConfeaService;
    using System.Threading.Tasks;

    [ServiceContract]
    public interface IConsultaRnpService
    {
        [OperationContract, WebGet(UriTemplate = "/ConsultaRNP?chaveAcesso={chaveAcesso}&cpf={cpf}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaRnp> ConsultaRNP(string chaveAcesso, string cpf);
    }
}
