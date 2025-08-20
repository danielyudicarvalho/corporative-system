namespace eCreaServico.Confea.RepositorioNacional
{
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using Commons.Log;
    using eCreaServico.Service.Confea.RepositorioNacional;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using static System.DateTime;

    partial class GerenciaArtNacional : ServiceBase
    {
        private readonly Container _container;
        private ILogger logger;
        private Timer timerGerenciaArtNacional;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                DateTime horaMarcada = Parse(ConfigurationManager.AppSettings["HoraMarcadaEnviarObterAnuidadeConfea"]);
                if (Now > horaMarcada)
                {
                    //se já passou do horário que deveria executar, executa no horário setado do próximo dia
                    horaMarcada = horaMarcada.AddDays(1);
                }

                TimeSpan timeSpan = horaMarcada.Subtract(Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public GerenciaArtNacional(Container container)
        {
            InitializeComponent();
            _container = container;
        }

        public void OnDebug()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> GerenciaArtNacional.cs - START Debug");
                timerGerenciaArtNacional_Tick(null);
                logger.Info("=========> GerenciaArtNacional.cs - STOP Debug");
            }
        }

        protected override void OnStart(string[] args)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> GerenciaArtNacional.cs - START do serviço");
                timerGerenciaArtNacional = new Timer(timerGerenciaArtNacional_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
            }
        }

        protected override void OnStop()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();
                logger.Info("=========> GerenciaArtNacional.cs - STOP do serviço");
                timerGerenciaArtNacional.Dispose();
            }
        }

        private void timerGerenciaArtNacional_Tick(object sender)
        {
            logger.Info("=> Gerencia Art Nacional - Início do processamento");

            var gerarJsonArtNacionalService = new GerarJsonArtNacionalService(_container);
            gerarJsonArtNacionalService.GerarJsonGerenciamento();

            logger.Info("=> Gerencia Art Nacional - Fim do processamento");
        }
    }
}
