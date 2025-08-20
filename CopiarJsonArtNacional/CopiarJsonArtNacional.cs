namespace CopiarJsonArtNacional
{
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using Commons.Log;

    partial class CopiarJsonArtNacional : ServiceBase
    {
        private readonly ILogger logger;
        private Timer _timerCopiarJsonArtNacional;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                DateTime horaMarcada = DateTime.Parse(ConfigurationManager.AppSettings["HoraExecucao"]);
                if (DateTime.Now > horaMarcada)
                {
                    //se já passou do horário que deveria executar, executa no horário setado do próximo dia
                    horaMarcada = horaMarcada.AddDays(1);
                }

                TimeSpan timeSpan = horaMarcada.Subtract(DateTime.Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public CopiarJsonArtNacional()
        {
            InitializeComponent();
            logger = new NLogLogger();
        }

        public void OnDebug()
        {
            logger.Info("=========> CopiarJsonArtNacional.cs - START Debug");
            timerCopiarJsonArtNacional_Tick(null);
            logger.Info("=========> CopiarJsonArtNacional.cs - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> CopiarJsonArtNacional.cs - START do serviço");
            _timerCopiarJsonArtNacional = new Timer(timerCopiarJsonArtNacional_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> CopiarJsonArtNacional.cs - STOP do serviço");
            _timerCopiarJsonArtNacional.Dispose();
        }

        private void timerCopiarJsonArtNacional_Tick(object sender)
        {
            logger.Info("=> Cópias Json Art Nacional - Início do processamento");

            new CopiarJsonArtNacionalService().CopiarArquivosJson(logger);

            logger.Info("=> Cópias Json Art Nacional - Fim do processamento");
        }
    }
}
