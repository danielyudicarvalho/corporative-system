namespace Wcf.Financeiro.Processamento
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IProcessamentoAposRecebimentoDeRetornoBancarioService
    {
        [OperationContract]
        string Processar(string chaveAcesso);
    }
}
