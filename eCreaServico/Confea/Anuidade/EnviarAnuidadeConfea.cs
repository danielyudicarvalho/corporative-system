using eCreaServico.Service.Confea.Anuidade.Interface;

namespace eCreaServico.Confea.Anuidade
{
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using Commons.Log;
    using static System.DateTime;

    partial class EnviarAnuidadeConfea : ServiceBase
    {
        private readonly ILogger _logger;
        private readonly IEnviarAnuidadeConfeaService _enviarAnuidadeConfeaService;
        private Timer _timerEnviarAnuidadeConfeaService;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private string ChaveDeAcessoConfea => ConfigurationManager.AppSettings["ChaveDeAcessoConfea"];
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

        public EnviarAnuidadeConfea(IEnviarAnuidadeConfeaService enviarAnuidadeConfeaService, ILogger logger)
        {
            InitializeComponent();
            _logger = logger;
            _enviarAnuidadeConfeaService = enviarAnuidadeConfeaService;
        }

        public void OnDebug()
        {
            _logger.Info("=========> EnviarAnuidadeConfea.cs - START Debug");
            timerEnviarAnuidadeConfeaService_Tick(null);
            _logger.Info("=========> EnviarAnuidadeConfea.cs - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> EnviarAnuidadeConfea.cs - START do serviço");
            _timerEnviarAnuidadeConfeaService = new Timer(timerEnviarAnuidadeConfeaService_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            _logger.Info("=========> EnviarAnuidadeConfea.cs - STOP do serviço");
            _timerEnviarAnuidadeConfeaService.Dispose();
        }

        private void timerEnviarAnuidadeConfeaService_Tick(object sender)
        {
            _logger.Info("=> Enviar anuidades ao confea - Início do processamento");
            _enviarAnuidadeConfeaService.Enviar(ChaveDeAcessoConfea);
            _logger.Info("=> Enviar anuidades ao confea - Fim do processamento");
        }
    }
}
