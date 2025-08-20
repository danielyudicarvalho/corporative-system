namespace TransmitirBoletoCaixa
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    public partial class TransmitirBoleto : ServiceBase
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

        public TransmitirBoleto(ILogger logger)
        {
            this.logger = logger;
            InitializeComponent();
        }

        public void OnDebug()
        {
            logger.Info("=========> Trasmitir boleto para Instituição financeira  - START Debug");
            timer_Tick(null);
            logger.Info("=========> Trasmitir boleto para Instituição financeira  - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> Trasmitir boleto para Instituição financeira  - START do serviço");
            timer = new Timer(timer_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> Trasmitir boleto para Instituição financeira  - STOP do serviço");
            timer.Dispose();
        }

        private void timer_Tick(object sender)
        {
            logger.Info("=========> Trasmitir boleto para Instituição financeira  - Início do processamento");

            var transmitirBoletoService = new TransmitirBoletoService(logger, ChaveDeAcessoUsuarioWbsCrea);
            transmitirBoletoService.Transmitir();

            logger.Info("=========> Trasmitir boleto para Instituição financeira  - Fim do processamento");
        }
    }
}
