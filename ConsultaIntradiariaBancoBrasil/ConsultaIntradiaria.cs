namespace ConsultaIntradiariaBancoBrasil
{
    using Commons.Log;
    using IntegracaoBancoDoBrasil;
    using System;

    public class ConsultaIntradiaria
    {
        private readonly ILogger _logger;
        private readonly string _chaveAcesso;

        public ConsultaIntradiaria(ILogger logger, string chaveAcesso)
        {
            _logger = logger;
            _chaveAcesso = chaveAcesso;
        }

        public void Consultar()
        {
            try
            {
                var client = new IntegracaoBancoDoBrasilServiceClient();
                client.ConsultaIntradiariaAsync(_chaveAcesso);
            }
            catch (Exception ex)
            {
                _logger.Error($"Não foi possível conectar ao WCF para consultar os boletos intradiários! Erro: {ex.Message}");
            }
        }
    }
}