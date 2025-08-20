namespace Wcf.Confea.Interface
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IEnviaSituacaoProfissionalConfea
    {
        [OperationContract]
        void Enviar(string sysKey);

        [OperationContract]
        void Receber(string sysKey);

        [OperationContract]
        void EnviarPorProfissionalSistema(string sysKey, int profissionalSistemaID);

        [OperationContract]
        void ReceberPorProfissionalSistema(string sysKey, int profissionalSistemaID);
    }
}