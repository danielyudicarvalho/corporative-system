namespace AtualizaSituacaoAposRetornoBancarioService
{
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using Commons.Log;
    using static System.DateTime;

    public partial class AtualizarSituacao : ServiceBase
    {
        private readonly ILogger logger;
        private string ChaveDeAcessoUsuarioWbsCrea => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        
        private Timer timer;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"])).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                var horaMarcada = Now.AddMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"]));
                var timeSpan = new TimeSpan(horaMarcada.Day, horaMarcada.Hour, horaMarcada.Minute, horaMarcada.Second, horaMarcada.Millisecond);
                return Convert.ToInt32(timeSpan.TotalMinutes);
            }
        }

        public AtualizarSituacao(ILogger logger)
        {
            this.logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            logger.Info("=========> START Debug");
            timer_Tick(null);
            logger.Info("=========> STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> START do serviço");
            timer = new Timer(timer_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> STOP do serviço");
            timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            logger.Info("=========> Início do processamento");

            var transmitirBoletoService = new AtualizarSituacaoService(logger, ChaveDeAcessoUsuarioWbsCrea);
            transmitirBoletoService.Processar();

            logger.Info("=========> Fim do processamento");
        }
    }
}
