namespace ProcessarReceitaAgronomica
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    public partial class ProcessarReceita : ServiceBase
    {
        private readonly ILogger logger;
        private string ChaveDeAcessoUsuarioWbsCrea => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        private int QuantidadeDeRegistros => int.Parse(ConfigurationManager.AppSettings["QuantidadeDeRegistros"]);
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

        public ProcessarReceita(ILogger logger)
        {
            this.logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            logger.Info("=========> Processar Receita - START Debug");
            timer_Tick(null);
            logger.Info("=========> Processar Receita - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> Processar Receita - START do serviço");
            timer = new Timer(timer_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> Processar Receita- STOP do serviço");
            timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            logger.Info("=========> Início do processamento");

            var processarReceitaService = new ProcessarReceitaService(logger, ChaveDeAcessoUsuarioWbsCrea,QuantidadeDeRegistros);
            processarReceitaService.Processar();
            logger.Info("=========> Fim do processamento");
        }
    }
}