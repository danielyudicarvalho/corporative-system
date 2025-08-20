using System;
using Commons.Log;

namespace ProcessarReceitaAgronomica
{
    public class ProcessarReceitaService
    {
        private readonly ILogger logger;

        private readonly string chaveAcesso;

        private readonly int quantidadeRegistros;

        public ProcessarReceitaService(ILogger logger, string chaveAcesso, int quantidadeRegistros)
        {
            this.logger = logger;
            this.chaveAcesso = chaveAcesso;
            this.quantidadeRegistros = quantidadeRegistros;
        }

        public void Processar()
        {
            try
            {
                var client = new WCFProcessar.ProcessarReceitaServiceClient();
                client.InnerChannel.OperationTimeout = new TimeSpan(0,0,5,10);

                var strRetorno = client.Processar(quantidadeRegistros, chaveAcesso);

                foreach (var s in strRetorno)
                {
                    logger.Info(s);
                }
                strRetorno = client.ProcessarReceitasValidandoWbsIagro(quantidadeRegistros, chaveAcesso);
                foreach (var s in strRetorno)
                {
                    logger.Info(s);
                }

            }
            catch (Exception ex)
            {
                logger.Error("Não foi possível conectar ao WCF para processar as receitas!");
                logger.Error(ex);
            }
        }
    }
}
