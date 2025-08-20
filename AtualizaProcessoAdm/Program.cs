namespace AtualizaProcessoAdm
{
    using Commons.Log;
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
            //new AtualizarService(logger).OnDebug();
            //return;

            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new AtualizarService(logger)
            };
            ServiceBase.Run(ServicesToRun);
        }
    }
}
