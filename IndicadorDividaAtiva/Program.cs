using System.ServiceProcess;
using Commons.Log;

namespace IndicadorDividaAtiva
{
    static class Program
    {
        private static readonly ILogger logger;

        static Program()
        {
            logger = new NLogLogger();
        }
        static void Main()
        {
            //new ProcessarService(logger).OnDebug();
            //return;


            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new ProcessarService(logger) 
            };
            ServiceBase.Run(ServicesToRun);
        }
    }
}
