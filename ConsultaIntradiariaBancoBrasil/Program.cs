namespace ConsultaIntradiariaBancoBrasil
{
    using Commons.Log;
    using System;
    using System.ServiceProcess;

    static class Program
    {
        private static readonly ILogger _logger;

        static Program()
        {
            _logger = new NLogLogger();
        }

        static void Main()
        {
            try
            {
                //new ConsultaIntradiariaService(_logger).OnDebug();
                //return;

                ServiceBase.Run(new ServiceBase[] { new ConsultaIntradiariaService(_logger) });
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }
        }
    }
}