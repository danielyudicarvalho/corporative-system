namespace AtualizarInserirAnuidadeServico
{
    using Commons.Log;
    using CrossCutting.Logic;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System.ServiceProcess;

    static class Program
    {
        private static readonly ILogger Logger;

        static Program()
        {
            Logger = new NLogLogger();
            var container = new Container();
            container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(container);
            container.Verify();
        }

        static void Main()
        {
            //new AtualizarInserirTitulosDeAnuidade(Logger).OnDebug();
            //return;

            var servicesToRun = new ServiceBase[]
            {
                new AtualizarInserirTitulosDeAnuidade(Logger)
            };
            ServiceBase.Run(servicesToRun);
        }
    }
}