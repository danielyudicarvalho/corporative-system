namespace Wcf.Confea.Interface
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IConsultaRnp
    {
        [OperationContract]
        DataContract.ConfeaService.ConsultaRnp ConsultaRNP(string sysKey, string cpf);
    }
}
