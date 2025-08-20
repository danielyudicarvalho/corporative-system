namespace GerarJsonServico
{
    using Commons.Log;
    using CrossCutting.Logic;
    using RepositorioNacional;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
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
            try
            {
                //new GerarJsonService(Container).OnDebug();
                //return;

                ServiceBase.Run(new ServiceBase[] { new GerarJsonService(Container) });
            }
            catch (Exception e)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var logger = Container.GetInstance<ILogger>();
                    logger.Error(e);
                }
            }
        }
    }
}