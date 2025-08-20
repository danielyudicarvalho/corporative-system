namespace Wcf.Confea.Interface
{
    using DataContract.Architecture;
    using System.ServiceModel;
    using System.Threading.Tasks;

    [ServiceContract]
    public interface IEnviarProfissionalVistoAoConfea
    {
        [OperationContract]
        Task<RetornoBase> Transmitir(string chaveAcesso);
    }
}