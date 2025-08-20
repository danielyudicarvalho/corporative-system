namespace EnviarAnuidadeConfeaServico
{
    using CrossCutting.Logic;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System.ServiceProcess;

    static class Program
    {
        static readonly Container Container;

        static Program()
        {
            Container = new Container();
            Container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(Container);
            Container.Verify();
        }

        static void Main()
        {
            //new EnviarAnuidadeConfea(Container).OnDebug();
            //return;

            var servicesToRun = new ServiceBase[]
            {
                new EnviarAnuidadeConfea(Container)
            };
            ServiceBase.Run(servicesToRun);
        }
    }
}