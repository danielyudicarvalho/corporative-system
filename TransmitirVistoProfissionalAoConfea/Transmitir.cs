namespace TransmitirVistoProfissionalAoConfea
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    public partial class Transmitir : ServiceBase
    {
        private readonly ILogger _logger;
        private Timer _timer;

        public Transmitir(ILogger logger)
        {
            _logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            _logger.Info("=========> Transmitir Visto ao CONFEA - START Debug");
            timer_Tick(null);
            _logger.Info("=========> Transmitir Visto ao CONFEA - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> Transmitir Visto ao CONFEA - START do Serviço");
            _timer = new Timer(timer_Tick, null, ExecutarAposIniciarServico(), Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds));
        }

        protected override void OnStop()
        {
            _logger.Info("=========> Transmitir Visto ao CONFEA - STOP do Serviço");
            _timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            _logger.Info("=========> Início do processamento");

            var transmitir = new TransmitirService(_logger, ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"]);
            transmitir.Transmitir();

            _logger.Info("=========> Fim do processamento");
        }
        private int ExecutarAposIniciarServico()
        {
            var horaMarcada = Parse(ConfigurationManager.AppSettings["HoraExecucao"]);
            if (Now > horaMarcada) horaMarcada = horaMarcada.AddDays(1);

            return Convert.ToInt32(horaMarcada.Subtract(Now).TotalMilliseconds);
        }
    }
}