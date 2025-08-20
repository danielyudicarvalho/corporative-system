namespace IndicadorDividaAtiva
{

    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using Commons.Log;
    using  static System.DateTime;
    public partial class ProcessarService : ServiceBase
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

        public ProcessarService(ILogger logger)
        {
            this.logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            logger.Info("=========> Processar atualização Dívida Ativa ADM - START Debug");
            TimerTickAsync(null);
            logger.Info("=========> Processar atualização Dívida Ativa ADM - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> Processar atualização Dívida Ativa ADM- START do Serviço");
            timer = new Timer(TimerTickAsync, null, ExecutarAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> Processar atualização Dívida Ativa ADM - STOP do Serviço");
            timer.Dispose();
        }

        private void TimerTickAsync(object sender)
        {
            logger.Info("=========> Início do processamento");

            var atualizar = new IndicadorDividaAtivaAdmService(logger, ChaveDeAcessoUsuarioWbsCrea);
            atualizar.Processar();

            logger.Info("=========> Fim do processamento");
        }
    }
}
