namespace Wcf.Financeiro.ArquivoRetorno
{
    using Application.ViewModel.Financeiro;
    using DataContract.Architecture;
    using System.ServiceModel;

    [ServiceContract]
    public interface IBaixarArquivoRetornoCaixaService
    {
        [OperationContract]
        RetornoBase BaixarArquivo(ArquivoRetornoCaixaViewModel arquivo, string chaveAcesso);
    }
}