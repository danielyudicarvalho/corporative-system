namespace BaixarParcelaPagaAnuidadeRetornoOnline
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    partial class BaixarParcelaPagaAnuidadeRetornoOnlineServico : ServiceBase
    {
        private readonly ILogger _logger;
        private Timer _timerBaixarParcelaPagaRetornoOnline;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"])).TotalMilliseconds);

        public BaixarParcelaPagaAnuidadeRetornoOnlineServico()
        {
            InitializeComponent();
            _logger = new NLogLogger();
        }

        public void OnDebug()
        {
            _logger.Info("=========> BaixarParcelaPagaAnuidadeRetornoOnline.cs - START Debug");
            TimerBaixarParcelaPagaRetornoOnline_Tick(null);
            _logger.Info("=========> BaixarParcelaPagaAnuidadeRetornoOnline.cs - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> BaixarParcelaPagaAnuidadeRetornoOnline.cs - START do serviço");
            _timerBaixarParcelaPagaRetornoOnline = new Timer(TimerBaixarParcelaPagaRetornoOnline_Tick, null, Now.AddMinutes(1).Millisecond, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            _logger.Info("=========> BaixarParcelaPagaAnuidadeRetornoOnline.cs - STOP do serviço");
            _timerBaixarParcelaPagaRetornoOnline.Dispose();
        }

        private void TimerBaixarParcelaPagaRetornoOnline_Tick(object sender)
        {
            _logger.Info("=> Baixar Parcela Paga Pelo Retorno Online - Início do processamento");
            new BaixarParcelaPagaAnuidadeRetornoOnlineService().Baixar();
            _logger.Info("=> Baixar Parcela Paga Pelo Retorno Online - Fim do processamento");
        }
    }
}