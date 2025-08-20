namespace AtualizaProcessoAdm
{
    using System;
    using Commons.Log;
    public class CriarVolumeService
    {
        private readonly ILogger logger;
        private readonly string chaveAcesso;

        public CriarVolumeService(ILogger logger, string chaveAcesso)
        {
            this.logger = logger;
            this.chaveAcesso = chaveAcesso;
        }

        public void Criar()
        {
            try
            {
                var client = new WCFService.ProcessoAdmServiceClient();
                logger.Info(client.CriarVolume(chaveAcesso));
            }
            catch (Exception e)
            {
                logger.Error(e);
            }
        }
    }
}
