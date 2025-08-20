namespace GerarProcessoAnuidadeCobrancaServico
{
    using Commons.Log;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class GerarProcessoAnuidadeCobranca : ServiceBase
    {
        private readonly Container _container;
        private ILogger logger;
        private Timer _timerGerarProcessoAnuidadeCobranca;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                var horaMarcada = Parse(ConfigurationManager.AppSettings["HoraExecucao"]);
                if (Now > horaMarcada)
                    horaMarcada = horaMarcada.AddDays(1);

                var timeSpan = horaMarcada.Subtract(Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public GerarProcessoAnuidadeCobranca(Container container)
        {
            InitializeComponent();
            _container = container;
        }

        public void OnDebug()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> GerarProcessoAnuidadeCobranca.cs - START Debug");
                timerGerarProcessoAnuidadeCobranca_Tick(null);
                logger.Info("=========> GerarProcessoAnuidadeCobranca.cs - STOP Debug");
            }
        }

        protected override void OnStart(string[] args)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> GerarProcessoAnuidadeCobranca.cs - START do serviço");
                _timerGerarProcessoAnuidadeCobranca = new Timer(timerGerarProcessoAnuidadeCobranca_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
            }
        }

        protected override void OnStop()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> GerarProcessoAnuidadeCobranca.cs - STOP do serviço");
                _timerGerarProcessoAnuidadeCobranca.Dispose();
            }
        }

        private void timerGerarProcessoAnuidadeCobranca_Tick(object sender)
        {
            var gerarProcessoAnuidadeCobrancaService = new GerarProcessoAnuidadeCobrancaService(_container);

            logger.Info("=> Gerar Processo de Anuidadede Cobrança - Início do processamento");
            gerarProcessoAnuidadeCobrancaService.GerarProcesso();
            logger.Info("=> Gerar Processo de Anuidadede Cobrança - Fim do processamento");
        }
    }
}
