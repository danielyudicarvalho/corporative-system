using System.ServiceModel;
using System.ServiceModel.Web;


namespace Wcf.Confea.Api
{

    using DataContract.ConfeaService;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Threading.Tasks;

    [ServiceContract]
    public interface IProfissionalService
    {
        [OperationContract, WebGet(UriTemplate = "/ObterPorCpf?chaveAcesso={chaveAcesso}&cpf={cpf}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaRnp> ObterPorCpf(string chaveAcesso, string cpf);

        [OperationContract, WebGet(UriTemplate = "/ObterPorRnp?chaveAcesso={chaveAcesso}&rnp={rnp}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<ConsultaRnp> ObterPorRnp(string chaveAcesso, string rnp);

        [OperationContract, WebGet(UriTemplate = "/AtualizarRNP?chaveAcesso={chaveAcesso}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<string> AtualizarRNP(string chaveAcesso);

        [OperationContract, WebGet(UriTemplate = "/AtualizarRNPAtivosPorUfDeRegistro?chaveAcesso={chaveAcesso}&uf={uf}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<string> AtualizarRNPAtivosPorUfDeRegistro(string chaveAcesso, EUF uf);

        [OperationContract, WebGet(UriTemplate = "/AtualizarRNPAtivosPorProfissionalID?chaveAcesso={chaveAcesso}&profissionalID={profissionalID}", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json)]
        Task<string> AtualizarRNPAtivosPorProfissionalID(string chaveAcesso, int profissionalID);
    }
}
