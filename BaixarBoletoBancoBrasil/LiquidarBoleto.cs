namespace LiquidarBoletoBancoBrasil
{
    using Commons.Log;
    using IntegracaoBancoDoBrasil;
    using System;

    public class LiquidarBoleto
    {
        private readonly ILogger _logger;
        private readonly string _chaveAcesso;

        public LiquidarBoleto(ILogger logger, string chaveAcesso)
        {
            _logger = logger;
            _chaveAcesso = chaveAcesso;
        }

        public void Liquidar()
        {
            try
            {
                var client = new IntegracaoBancoDoBrasilServiceClient();
                client.LiquidarBoletosAgendadosOuLiquidadosAsync(_chaveAcesso);
            }
            catch (Exception ex)
            {
                _logger.Error($"Não foi possível conectar ao WCF para liquidar os boletos agendados/liquidados! Erro: {ex.Message}");
            }
        }
    }
}