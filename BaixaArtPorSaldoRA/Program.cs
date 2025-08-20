namespace BaixaArtPorSaldoRA
{
    using Commons.Log;
    using CrossCutting.Logic;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.ServiceProcess;

    static class Program
    {
        static readonly Container _container;

        static Program()
        {
            _container = new Container();
            _container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(_container);
            _container.Verify();
        }

        static void Main()
        {
            try
            {
                //new BaixarBoletos(_container).OnDebug();
                //return;

                ServiceBase.Run(new ServiceBase[] { new BaixarBoletos(_container) });
            }
            catch (Exception e)
            {
                using (ThreadScopedLifestyle.BeginScope(_container))
                {
                    _container.GetInstance<ILogger>().Error(e);
                }
            }
        }
    }
}