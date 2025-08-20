namespace TransmitirBoletoCaixa
{
    using System;
    using System.ServiceProcess;
    using Commons.Log;

    static class Program
    {
        private static readonly ILogger logger;

        static Program()
        {
            logger = new  NLogLogger();
        }

        static void Main()
        {
            try
            {
                //new TransmitirBoleto(logger).OnDebug();
                //return;

                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                    new TransmitirBoleto(logger)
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