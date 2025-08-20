namespace Wcf.Processo.Administrativo
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IProcessoAdmService
    {
        [OperationContract]
        string CriarVolume(string sysKey);
    }
}
