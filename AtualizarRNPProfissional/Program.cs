namespace AtualizarRNPProfissional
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

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            //new Atualizar(logger).OnDebug();
            //return;

            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new Atualizar(logger)
            };
            ServiceBase.Run(ServicesToRun);
        }
    }
}
