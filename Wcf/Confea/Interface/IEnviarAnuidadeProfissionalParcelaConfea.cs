namespace Wcf.Confea.Interface
{
    using DataContract.Architecture;
    using System.ServiceModel;

    [ServiceContract]
    public interface IEnviarAnuidadeProfissionalParcelaConfea
    {
        [OperationContract]
        RetornoBase EnviarParcelasNaoEnviadasAoConfeaPorProfissional(string sysKey, int profissionalSistemaID);

        [OperationContract]
        RetornoBase EnviarParcelasNaoEnviadasAoConfeaPorProfissionalPeloEcrea(string chaveAcesso, int profissionalSistemaID);
    }
}