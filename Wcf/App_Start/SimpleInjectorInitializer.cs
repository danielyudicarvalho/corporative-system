[assembly: WebActivator.PostApplicationStartMethod(typeof(Wcf.App_Start.SimpleInjectorInitializer), "Initialize")]
namespace Wcf.App_Start
{
    using Automapper;
    using Confea;
    using Confea.Interface;
    using CrossCutting.Logic;
    using SimpleInjector;
    using SimpleInjector.Integration.Wcf;
    using SimpleInjector.Lifestyles;

    public static class SimpleInjectorInitializer
    {
        /// <summary>Initialize the container and register it for the WCF ServiceHostFactory.</summary>
        public static void Initialize()
        {
            AutomapperConfiguracao.CriaMapeamentos();

            var container = new Container();

            container.Options.DefaultScopedLifestyle = new AsyncScopedLifestyle();
            InitializeContainer(container);
            container.Verify();
            SimpleInjectorServiceHostFactory.SetContainer(container);
        }

        private static void InitializeContainer(Container container)
        {
            SimpleInjectorContainer.Register(container);

            var lifestyle = Lifestyle.Scoped;
            container.Register<IConsultaAnuidadeConfea, ConsultaAnuidadeConfea>(lifestyle);
            container.Register<IConsultaRnp, ConsultaRnp>(lifestyle);
            container.Register<IEnviarAnuidadeProfissionalParcelaConfea, EnviarAnuidadeProfissionalParcelaConfea>(lifestyle);
        }
    }
}