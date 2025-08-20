namespace Wcf.Financeiro.Boleto.BB
{
    using System;
    using System.ServiceModel;
    using System.Threading.Tasks;

    [ServiceContract]
    public interface IIntegracaoBancoDoBrasilService
    {
        [OperationContract]
        Task<string> TransmitirRegistroBoletos(string chaveAcesso);

        [OperationContract]
        Task<bool> TransmitirRegistroBoleto(string chaveAcesso, int boletoID, int usuarioID);

        [OperationContract]
        Task<string> TransmitirBaixaBoletos(string chaveAcesso);

        [OperationContract]
        Task<bool> TransmitirBaixaBoleto(string chaveAcesso, int boletoID, int usuarioID);

        [OperationContract]
        Task<string> ConsultaIntradiaria(string chaveAcesso);

        [OperationContract]
        Task<string> ConsultaBoletosLiquidados(string chaveAcesso, DateTime dataInicioMovimento, DateTime dataFimMovimento);

        [OperationContract]
        Task<string> LiquidarBoletosAgendadosOuLiquidados(string chaveAcesso);

        [OperationContract]
        Task<string> LiquidarBoletoAgendadoOuLiquidado(string chaveAcesso, string nossoNumero, int usuarioID);

        [OperationContract]
        Task<string> ConsultaBoletoTransmitido(string nossoNumero, int usuarioID);
    }
}