using System.ServiceModel;
using System.ServiceModel.Web;
using Wcf.DataContract.Architecture;

namespace Wcf.Confea.Api
{
    using DataContract.ConfeaService;
    using System.Threading.Tasks;

    [ServiceContract]
    public interface IInserirAnuidadeConfeaService
    {
        [OperationContract, WebGet(UriTemplate = "/InserirAnuidade?chaveAcesso={chaveAcesso}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> InserirAnuidade(string chaveAcesso);

        [OperationContract, WebGet(UriTemplate = "/InserirAnuidadeVisto?chaveAcesso={chaveAcesso}&maxPessoaID={maxPessoaID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> InserirAnuidadeVisto(string chaveAcesso, int maxPessoaID = 0);

        [OperationContract, WebGet(UriTemplate = "/InserirAnuidadeExercicioAtualEmAberto?chaveAcesso={chaveAcesso}&maxPessoaID={maxPessoaID}&limiteDeRegistros={limiteDeRegistros}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> InserirAnuidadeExercicioAtualEmAberto(string chaveAcesso, int maxPessoaID = 0, int limiteDeRegistros = 500);
    }
}
