namespace Wcf.RecuperacaoCredito
{
    using System.ServiceModel;

    [ServiceContract]
    public interface IRecuperacaoCreditoService
    {
        [OperationContract]
        string AtualizarPagamentoPorRetornoBancario(string sysKey);


        [OperationContract]
        string InserirAnuidadeProfissionalEmpresaAposQuitacao(string sysKey);
    }
}