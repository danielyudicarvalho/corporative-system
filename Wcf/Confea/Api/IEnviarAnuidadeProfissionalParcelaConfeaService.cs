using System.ServiceModel;
using System.ServiceModel.Web;


namespace Wcf.Confea.Api
{
    using DataContract.ConfeaService;
    using System.Threading.Tasks;
    using Wcf.DataContract.Architecture;

    [ServiceContract]
    public interface IEnviarAnuidadeProfissionalParcelaConfeaService
    {
        [OperationContract, WebGet(UriTemplate = "/EnviarParcelasNaoEnviadasAoConfeaPorProfissional?chaveAcesso={chaveAcesso}&profissionalSistemaID={profissionalSistemaID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> EnviarParcelasNaoEnviadasAoConfeaPorProfissional(string chaveAcesso, int profissionalSistemaID);

        [OperationContract, WebGet(UriTemplate = "/EnviarParcelasNaoEnviadasAoConfeaPorProfissionalPeloEcrea?chaveAcesso={chaveAcesso}&profissionalSistemaID={profissionalSistemaID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> EnviarParcelasNaoEnviadasAoConfeaPorProfissionalPeloEcrea(string chaveAcesso, int profissionalSistemaID);

        [OperationContract, WebGet(UriTemplate = "/EnviarParcelasNaoEnviadasAoConfeaPorProfissionais?chaveAcesso={chaveAcesso}&totalDeRegistros={totalDeRegistros}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> EnviarParcelasNaoEnviadasAoConfeaPorProfissionais(string chaveAcesso, int totalDeRegistros);

        [OperationContract, WebGet(UriTemplate = "/EnviarAnuidadesNaoEnviadasAoConfeaPorProfissional?chaveAcesso={chaveAcesso}&profissionalSistemaID={profissionalSistemaID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<RetornoBase> EnviarAnuidadesNaoEnviadasAoConfeaPorProfissional(string chaveAcesso, int profissionalSistemaID);


    }
}