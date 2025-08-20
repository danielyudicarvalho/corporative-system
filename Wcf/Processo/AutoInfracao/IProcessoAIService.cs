namespace Wcf.Processo.AutoInfracao
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IProcessoAIService
    {
        [OperationContract]
        string AtualizarDataPrevisaoTermoInicial(string sysKey);
    }
}
