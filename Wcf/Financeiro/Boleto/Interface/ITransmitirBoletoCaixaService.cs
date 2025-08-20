namespace Wcf.Financeiro.Boleto.Interface
{
    using System.ServiceModel;

    [ServiceContract]
    public interface ITransmitirBoletoCaixaService
    {
        [OperationContract]
        void TransmitirBoletos(string chaveAcesso);

        [OperationContract]
        bool TransmitirBoleto(int boletoID, int usuarioID, string chaveAcesso);

        [OperationContract]
        void TransmitirBoletosSegundaVia(string chaveAcesso);

        [OperationContract]
        bool TransmitirBoletoSegundaVia(int boletoID, int usuarioID, string chaveAcesso);

        [OperationContract]
        void TransmitirBoletosCancelados(string chaveAcesso);

        [OperationContract]
        bool TransmitirBoletoCancelado(int boletoID, int usuarioID, string chaveAcesso);

        [OperationContract]
        string ConsultarBoletoCaixa(string chaveAcesso, string nossoNumero);
    }
}