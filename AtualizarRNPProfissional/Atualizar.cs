namespace AtualizarRNPProfissional
{
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using Commons.Log;
    using static System.DateTime;
    public partial class Atualizar : ServiceBase
    {
        private readonly ILogger logger;
        private string ChaveDeAcessoUsuarioWbsCrea => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmHoras"])).TotalMilliseconds);

        private Timer timer;
        private int ExecutarAposIniciarServico
        {
            get
            {
                var horaMarcada = Now.AddMinutes(FrequenciaExecucao);
                var timeSpan = new TimeSpan(horaMarcada.Day, horaMarcada.Hour, horaMarcada.Minute, horaMarcada.Second, horaMarcada.Millisecond);
                return Convert.ToInt32(timeSpan.TotalMinutes);
            }
        }

        public Atualizar(ILogger logger)
        {
            this.logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            logger.Info("=========> Atualizar RNP - START Debug");
            timer_TickAsync(null);
            logger.Info("=========> Atualizar RNP - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> Atualizar RNP- START do Serviço");
            timer = new Timer(timer_TickAsync, null, ExecutarAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> Atualizar RNP - STOP do Serviço");
            timer.Dispose();
        }

        private void timer_TickAsync(object sender)
        {
            logger.Info("=========> Início do processamento");

            var atualizar = new AtualizarService(logger, ChaveDeAcessoUsuarioWbsCrea);
            atualizar.Atualizar();

            logger.Info("=========> Fim do processamento");
        }
    }
}
