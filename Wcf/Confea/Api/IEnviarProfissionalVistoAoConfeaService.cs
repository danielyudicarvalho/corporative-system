using System.ServiceModel;
using System.ServiceModel.Web;
using System.Threading.Tasks;
using Wcf.DataContract.Architecture;

namespace Wcf.Confea.Api
{

    using DataContract.ConfeaService;
    using System.Threading.Tasks;

    [ServiceContract]
    public interface IEnviarProfissionalVistoAoConfeaService
    {
        [OperationContract, WebGet(UriTemplate = "/Transmitir?chaveAcesso={chaveAcesso}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> Transmitir(string chaveAcesso);
    }
}