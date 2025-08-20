namespace AtualizarPagamentoRecuperacaoCredito
{
    using System;
    using System.ServiceProcess;
    using Commons.Log;
    static class Program
    {
        private static readonly ILogger logger;
        static Program()
        {
            logger = new NLogLogger();
        }

        static void Main()
        {
            try
            {
                //new AtualizarPagamento(logger).OnDebug();
                //return;

                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                    new AtualizarPagamento(logger) 
                };
                ServiceBase.Run(ServicesToRun);
            }
            catch (Exception e)
            {
                logger.Error(e);
            }
        }
    }
}
