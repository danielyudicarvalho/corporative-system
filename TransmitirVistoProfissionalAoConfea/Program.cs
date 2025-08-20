namespace TransmitirVistoProfissionalAoConfea
{
    using Commons.Log;
    using System;
    using System.ServiceProcess;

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
                //new Transmitir(logger).OnDebug(); 
                //return;

               ServiceBase.Run(new ServiceBase[] { new Transmitir(logger) });
            }
            catch (Exception e)
            {
                logger.Error(e);
            }
        }
    }
}