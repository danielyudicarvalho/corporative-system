namespace ConsultaIntradiariaBancoBrasil
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class ConsultaIntradiariaService : ServiceBase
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

        public ConsultaIntradiariaService(ILogger logger)
        {
            _logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            _logger.Info("=========> Consulta Intradiaria BB - START Debug");
            timer_Tick(null);
            _logger.Info("=========> Consulta Intradiaria BB - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> Consulta Intradiaria BB - START do serviço");
            _timer = new Timer(timer_Tick, null, _executarServicosAposInicio, _frequenciaExecucao);
        }

        protected override void OnStop()
        {
            _logger.Info("=========> Consulta Intradiaria BB - STOP do serviço");
            _timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            _logger.Info("=========> Consulta Intradiaria BB - Início Processamento");

            var consultaIntradiaria = new ConsultaIntradiaria(_logger, _chaveAcesso);
            consultaIntradiaria.Consultar();

            _logger.Info("=========> Consulta Intradiaria BB - Fim Processamento");
        }
    }
}