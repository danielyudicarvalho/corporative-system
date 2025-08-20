namespace EnviarAnuidadeConfeaServico
{
    using Commons.Log;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class EnviarAnuidadeConfea : ServiceBase
    {
        private readonly Container _container;
        private ILogger _logger;
        private Timer _timerEnviarAnuidadeConfeaService;
        private string _chaveDeAcessoUsuarioWbsCrea => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        private int _totalDeRegistros => int.Parse(ConfigurationManager.AppSettings["TotalDeRegistros"]);
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"])).TotalMilliseconds);
        private int ExecutarAposIniciarServico
        {
            get
            {
                var horaMarcada = Now.AddMinutes(FrequenciaExecucao);
                var timeSpan = new TimeSpan(horaMarcada.Day, horaMarcada.Hour, horaMarcada.Minute, horaMarcada.Second, horaMarcada.Millisecond);
                return Convert.ToInt32(timeSpan.TotalMinutes);
            }
        }

        public EnviarAnuidadeConfea(Container container)
        {
            InitializeComponent();
            _container = container;
        }

        public void OnDebug()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                _logger = _container.GetInstance<ILogger>();

                _logger.Info("=========> EnviarAnuidadeConfea.cs - START Debug");
                timerEnviarAnuidadeConfeaService_Tick(null);
                _logger.Info("=========> EnviarAnuidadeConfea.cs - STOP Debug");
            }
        }

        protected override void OnStart(string[] args)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                _logger = _container.GetInstance<ILogger>();

                _logger.Info("=========> EnviarAnuidadeConfea.cs - START do serviço");
                _timerEnviarAnuidadeConfeaService = new Timer(timerEnviarAnuidadeConfeaService_Tick, null, ExecutarAposIniciarServico, FrequenciaExecucao);
            }
        }

        protected override void OnStop()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                _logger = _container.GetInstance<ILogger>();

                _logger.Info("=========> EnviarAnuidadeConfea.cs - STOP do serviço");
                _timerEnviarAnuidadeConfeaService.Dispose();
            }
        }

        private void timerEnviarAnuidadeConfeaService_Tick(object sender)
        {
            _logger.Info("=> Enviar anuidades ao confea - Início do processamento");
            new EnviarAnuidadeConfeaService(_container, _logger, _chaveDeAcessoUsuarioWbsCrea, _totalDeRegistros).Enviar();
            _logger.Info("=> Enviar anuidades ao confea - Fim do processamento");
        }
    }
}