namespace AtualizaProcessoAI
{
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
