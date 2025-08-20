namespace AtualizaProcessoAI
{
    using WCFProcessoAI;
    using System;
    using Commons.Log;
    public class AtualizarDataPrevisaoTermoInicialService
    {
        private readonly ILogger logger;
        private readonly string chaveAcesso;
        public AtualizarDataPrevisaoTermoInicialService(ILogger logger, string chaveAcesso)
        {
            this.logger = logger;
            this.chaveAcesso = chaveAcesso;
        }
        public void Atualizar()
        {
            try
            {
                var client = new ProcessoAIServiceClient();
                client.AtualizarDataPrevisaoTermoInicialAsync(chaveAcesso);
            }
            catch (Exception e)
            {
                logger.Error(e);
            }
        }

    }
}
