using System;
using Commons.Log;
using IndicadorDividaAtiva.IndicadorDividaAdmService;

namespace IndicadorDividaAtiva
{
    public class IndicadorDividaAtivaAdmService
    {
        private readonly ILogger logger;
        private readonly string chaveAcesso;

        public IndicadorDividaAtivaAdmService(ILogger logger, string chaveAcesso)
        {
            this.logger = logger;
            this.chaveAcesso = chaveAcesso;
        }

        public void Processar()
        {
            try
            {
                var client = new IndicadorDividaAtivaServiceClient();
                client.ProcessarAsync(chaveAcesso);
            }
            catch (Exception e)
            {
                logger.Error(e);
            }
        }
    }
}
