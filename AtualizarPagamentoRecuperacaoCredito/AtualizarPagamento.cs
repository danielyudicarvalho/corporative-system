namespace AtualizarPagamentoRecuperacaoCredito
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    public partial class AtualizarPagamento : ServiceBase
    {
        private readonly ILogger logger;
        private string ChaveDeAcessoUsuarioWbsCrea => ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
        private Timer timer;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"])).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                var horaMarcada = Now.AddMinutes(FrequenciaExecucao);
                var timeSpan = new TimeSpan(horaMarcada.Day, horaMarcada.Hour, horaMarcada.Minute, horaMarcada.Second, horaMarcada.Millisecond);
                return Convert.ToInt32(timeSpan.TotalMinutes);
            }
        }

        public AtualizarPagamento(ILogger logger)
        {
            this.logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            logger.Info("=========> Atualizar Pagamento RC - START Debug");
            timer_Tick(null);
            logger.Info("=========> Atualizar Pagamento RC - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> Atualizar Pagamento RC - START do serviço");
            timer = new Timer(timer_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> Atualizar Pagamento RC- STOP do serviço");
            timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            logger.Info("=========> Início do processamento");

            var atualizarPagamentoService = new AtualizarPagamentoService(logger, ChaveDeAcessoUsuarioWbsCrea);
            atualizarPagamentoService.ProcessarPagamento();

            atualizarPagamentoService.InserirAnuidadeAposQuitacao();

            logger.Info("=========> Fim do processamento");
        }
    }
}