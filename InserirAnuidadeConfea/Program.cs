namespace InserirAnuidadeConfea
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
            var servicesToRun = new ServiceBase[]
            {
                new InserirAnuidadesConfea(logger)
            };
            ServiceBase.Run(servicesToRun);

            //new InserirAnuidadesConfea(logger).OnDebug();
        }
    }
}
