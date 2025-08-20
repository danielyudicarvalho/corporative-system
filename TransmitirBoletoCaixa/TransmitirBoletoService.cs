namespace TransmitirBoletoCaixa
{
    using System;
    using Commons.Log;
    using IntegrassaoBBService;
    using WebServiceTransmitirBoletoCaixaService;
    public class TransmitirBoletoService
    {
        private readonly ILogger logger;
        private readonly string chaveAcesso;
        public TransmitirBoletoService(ILogger logger, string chaveAcesso)
        {
            this.logger = logger;
            this.chaveAcesso = chaveAcesso;
        }
        public void Transmitir()
        {
            try
            {
                TransmitirCaixa();
                TransmitirBancoDoBrasil();
            }
            catch (Exception ex)
            {
                logger.Error("Não foi possível conectar ao WCF para tranmitir os boletos para caixa!");
                logger.Error(ex);
            }
        }
        private void TransmitirBancoDoBrasil()
        {
            var bbClient = new IntegracaoBancoDoBrasilServiceClient();
            logger.Info(bbClient.TransmitirRegistroBoletos(chaveAcesso));
            logger.Info(bbClient.TransmitirBaixaBoletos(chaveAcesso));
        }
        private void TransmitirCaixa()
        {
            var clientCaixa = new TransmitirBoletoCaixaServiceClient();
            clientCaixa.TransmitirBoletos(chaveAcesso);
            clientCaixa.TransmitirBoletosCancelados(chaveAcesso);
        }
    }
}
