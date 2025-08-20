namespace AtualizaSituacaoAposRetornoBancarioService
{
    using System;
    using Commons.Log;
    public class AtualizarSituacaoService
    {
        private readonly ILogger logger;

        private readonly string chaveAcesso;

        public AtualizarSituacaoService(ILogger logger, string chaveAcesso)
        {
            this.logger = logger;
            this.chaveAcesso = chaveAcesso;
        }

        public void Processar()
        {
            try
            {
                var client = new ServiceReference.ProcessamentoAposRecebimentoDeRetornoBancarioServiceClient();
                logger.Info(client.Processar(chaveAcesso));
            }
            catch (Exception ex)
            {
                logger.Error("Não foi possível conectar ao WCF!");
                logger.Error(ex);
            }
        }
    }
}
