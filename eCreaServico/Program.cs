namespace eCreaServico
{
    using SimpleInjector;
    using Commons.Log;
    using CrossCutting.Logic;
    using eCreaServico.Confea.RepositorioNacional;
    using SimpleInjector.Lifestyles;
    using eCreaServico.Service.Confea.Anuidade;
    using eCreaServico.Service.Confea.Anuidade.Interface;
    using eCreaServico.Confea.Anuidade;

    static class Program
    {
        static readonly Container Container;

        static Program()
        {
            // 1. Create a new Simple Injector container
            Container = new Container();
            Container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();

            // 2. Configure the container (register)
            Container.Register<IAnuidadeEmpresaProfissionalService, AnuidadeEmpresaProfissionalService>(Lifestyle.Scoped);
            Container.Register<IEnviarAnuidadeConfeaService, EnviarAnuidadeConfeaService>(Lifestyle.Scoped);
            Container.Register<IInserirAnuidadesConfeaService, InserirAnuidadesConfeaService>(Lifestyle.Scoped);
            Container.Register<ILogger, NLogLogger>(Lifestyle.Scoped);

            SimpleInjectorContainer.Register(Container);

            // 3. Verify your configuration
            Container.Verify();
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            //var servicesToRun = new ServiceBase[]
            //{
            //    new AtualizarInserirTitulosDeAnuidade(auidadeEmpresaProfissionalService, logger),
            //    new EnviarAnuidadeConfea(new EnviarAnuidadeConfeaService(logger, anuidadeProfissionalApp), logger),
            //    new InserirAnuidadesConfea(inserirAnuidadesConfeaService, logger),
            //    new TransmitiArtNacional(Container).OnDebug(),
            //    new GerenciaArtNacional(Container).OnDebug()
            //};
            //ServiceBase.Run(servicesToRun);

            //new TransmitiArtNacional(Container).OnDebug();
            new GerenciaArtNacional(Container).OnDebug();
            //new AtualizarInserirTitulosDeAnuidade(Container).OnDebug();
            //new EnviarAnuidadeConfea(new EnviarAnuidadeConfeaService(logger, anuidadeProfissionalApp), logger).OnDebug();
            //new InserirAnuidadesConfea(inserirAnuidadesConfeaService, logger).OnDebug();
        }
    }
}
