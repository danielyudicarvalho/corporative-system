namespace LiquidarBoletoBancoBrasil
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class LiquidarBoletoService : ServiceBase
    {
        private readonly ILogger _logger;
        private string _chaveAcesso => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        private Timer _timer;
        private int _frequenciaExecucao => Convert.ToInt32(TimeSpan.FromMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"])).TotalMilliseconds);
        private int _executarServicosAposInicio
        {
            get
            {
                var horaMarcada = Now.AddMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"]));
                var timeSpan = new TimeSpan(horaMarcada.Day, horaMarcada.Hour, horaMarcada.Minute, horaMarcada.Second, horaMarcada.Millisecond);
                return Convert.ToInt32(timeSpan.TotalMinutes);
            }
        }

        public LiquidarBoletoService(ILogger logger)
        {
            _logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            _logger.Info("=========> Liquidar Boleto BB - START Debug");
            timer_Tick(null);
            _logger.Info("=========> Liquidar Boleto BB - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> Liquidar Boleto BB - START do serviço");
            _timer = new Timer(timer_Tick, null, _executarServicosAposInicio, _frequenciaExecucao);
        }

        protected override void OnStop()
        {
            _logger.Info("=========> Liquidar Boleto BB - STOP do serviço");
            _timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            _logger.Info("=========> Liquidar Boleto BB - Início Processamento");

            var liquidarBoleto = new LiquidarBoleto(_logger, _chaveAcesso);
            liquidarBoleto.Liquidar();

            _logger.Info("=========> Liquidar Boleto BB - Fim Processamento");
        }
    }
}