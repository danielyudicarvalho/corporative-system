namespace ConsultaLiquidadosBancoBrasil
{
    using Commons.Log;
    using IntegracaoBancoDoBrasil;
    using System;
    using static System.DateTime;

    public class ConsultaLiquidado
    {
        private readonly ILogger _logger;
        private readonly string _chaveAcesso;

        public ConsultaLiquidado(ILogger logger, string chaveAcesso)
        {
            _logger = logger;
            _chaveAcesso = chaveAcesso;
        }

        public void Consultar()
        {
            try
            {
                var client = new IntegracaoBancoDoBrasilServiceClient();
                var diaAnterior = Today.AddDays(-1);
                client.ConsultaBoletosLiquidadosAsync(_chaveAcesso, diaAnterior, diaAnterior);
            }
            catch (Exception ex)
            {
                _logger.Error($"Não foi possível conectar ao WCF para consultar os boletos liquidados! Erro: {ex.Message}");
            }
        }
    }
}