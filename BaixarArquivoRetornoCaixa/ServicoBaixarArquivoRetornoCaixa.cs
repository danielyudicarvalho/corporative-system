namespace BaixarArquivoRetornoCaixa
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class ServicoBaixarArquivoRetornoCaixa : ServiceBase
    {
        private readonly ILogger _logger;
        private Timer _timerGerenciaArtNacional;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"])).TotalMilliseconds);

        public ServicoBaixarArquivoRetornoCaixa(ILogger logger)
        {
            InitializeComponent();
            _logger = logger;
        }

        public void OnDebug()
        {
            _logger.Info("=========> Baixar arquivos de retorno da Caixa - START Debug");
            TimerBaixarArquivoRetornoCaixa_Tick(null);
            _logger.Info("=========> Baixar arquivos de retorno da Caixa - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> Baixar arquivos de retorno da Caixa - START do serviço");
            _timerGerenciaArtNacional = new Timer(TimerBaixarArquivoRetornoCaixa_Tick, null, Now.AddMinutes(1).Millisecond, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            _logger.Info("=========> Baixar arquivos de retorno da Caixa - STOP do serviço");
            _timerGerenciaArtNacional.Dispose();
        }

        private void TimerBaixarArquivoRetornoCaixa_Tick(object sender)
        {
            _logger.Info("=========> Baixar arquivos de retorno da Caixa - Início do processamento");
            new BaixarArquivoRetornoCaixaServico(_logger).BaixarArquivos();
            _logger.Info("=========> Baixar arquivos de retorno da Caixa - Fim do processamento");
        }
    }
}