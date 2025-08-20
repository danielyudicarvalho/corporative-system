namespace ConsultaLiquidadosBancoBrasil
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class ConsultaLiquidadosService : ServiceBase
    {
        private readonly ILogger _logger;
        private string _chaveAcesso => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        private Timer _timer;
        private int _frequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private int _executarServicosAposInicio
        {
            get
            {
                var horaMarcada = Parse(ConfigurationManager.AppSettings["HoraExecucao"]);
                if (Now > horaMarcada) horaMarcada = horaMarcada.AddDays(1);

                var timeSpan = horaMarcada.Subtract(Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public ConsultaLiquidadosService(ILogger logger)
        {
            _logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            _logger.Info("=========> Consulta Liquidados BB - START Debug");
            timer_Tick(null);
            _logger.Info("=========> Consulta Liquidados BB - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> Consulta Liquidados BB - START do serviço");
            _timer = new Timer(timer_Tick, null, _executarServicosAposInicio, _frequenciaExecucao);
        }

        protected override void OnStop()
        {
            _logger.Info("=========> Consulta Liquidados BB - STOP do serviço");
            _timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            _logger.Info("=========> Consulta Liquidados BB - Início Processamento");

            var consultaLiquidado = new ConsultaLiquidado(_logger, _chaveAcesso);
            consultaLiquidado.Consultar();

            _logger.Info("=========> Consulta Liquidados BB - Fim Processamento");
        }
    }
}