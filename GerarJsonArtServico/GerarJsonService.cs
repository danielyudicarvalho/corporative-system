namespace GerarJsonServico.RepositorioNacional
{
    using Commons.Log;
    using Service;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class GerarJsonService : ServiceBase
    {
        private readonly Container _container;
        private ILogger logger;
        private Timer timerTransmitiArtNacional;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                var horaMarcada = Parse(ConfigurationManager.AppSettings["HoraExecucao"]);
                if (Now > horaMarcada) horaMarcada = horaMarcada.AddDays(1);

                var timeSpan = horaMarcada.Subtract(Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public GerarJsonService(Container container)
        {
            InitializeComponent();
            _container = container;
        }

        public void OnDebug()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> GerarJsonService.cs - START Debug");
                timerGerarJson_Tick(null);
                logger.Info("=========> GerarJsonService.cs - STOP Debug");
            }
        }

        protected override void OnStart(string[] args)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> GerarJsonService.cs - START do serviço");
                timerTransmitiArtNacional = new Timer(timerGerarJson_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
            }
        }

        protected override void OnStop()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();
                logger.Info("=========> GerarJsonService.cs - STOP do serviço");
                timerTransmitiArtNacional.Dispose();
            }
        }

        private void timerGerarJson_Tick(object sender)
        {
            var gerarJsonArtNacionalService = new GerarJson(_container);

            logger.Info("=> Gerar Json Transmissão ART Nacional - Início do processamento");
            gerarJsonArtNacionalService.GerarJsonTransmissaoArtNacional();
            logger.Info("=> Gerar Json Transmissão ART Nacional - Fim do processamento");

            logger.Info("=> Gerar Json Gerenciamento ART Nacional - Início do processamento");
            gerarJsonArtNacionalService.GerarJsonGerenciamentoArtNacional();
            logger.Info("=> Gerar Json Gerenciamento ART Nacional - Fim do processamento");

            logger.Info("=> Gerar Json ART Mobile - Início do processamento");
            gerarJsonArtNacionalService.GerarJsonArtMobile();
            logger.Info("=> Gerar Json ART Mobile - Fim do processamento");

            logger.Info("=> Gerar Json Profissional Sistema Mobile - Início do processamento");
            gerarJsonArtNacionalService.GerarJsonProfissionalMobile();
            logger.Info("=> Gerar Json Profissional Sistema Mobile - Fim do processamento");
        }
    }
}