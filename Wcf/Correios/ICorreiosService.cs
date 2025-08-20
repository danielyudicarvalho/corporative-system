namespace Wcf.Correios
{
    using System.ServiceModel;
    using System.Threading.Tasks;
    using Wcf.DataContract.CorreiosService;

    [ServiceContract]
    public interface ICorreiosService
    {
        [OperationContract]
        ConsultaCep ConsultaCepOld(string sysKey, string cep);


        [OperationContract]
        Task<ConsultaCep> ConsultaCep(string sysKey, string cep);

    }
}
