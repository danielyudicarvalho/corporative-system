namespace AtualizarInserirAnuidadeServico
{
    using Commons.Log;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    public partial class AtualizarInserirTitulosDeAnuidade : ServiceBase
    {
        private readonly ILogger _logger;
        private Timer _timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromMinutes(int.Parse(ConfigurationManager.AppSettings["TempoDeExecucaoEmMinutos"])).TotalMilliseconds);

        public AtualizarInserirTitulosDeAnuidade(ILogger logger)
        {
            InitializeComponent();
            _logger = logger;
        }

        public void OnDebug()
        {
            _logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - START Debug");
            timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional_Tick(null);
            _logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - START do serviço");
            _timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional = new Timer(timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional_Tick, null, Now.AddMinutes(1).Millisecond, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            _logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - STOP do serviço");
            _timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional.Dispose();
        }

        private void timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional_Tick(object sender)
        {
            var anuidadeEmpresaProfissionalService = new AnuidadeEmpresaProfissionalService(_logger);

            _logger.Info("=> Inserir titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Início do processamento");
            anuidadeEmpresaProfissionalService.InserirAnuidades();
            _logger.Info("=> Inserir titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Fim do processamento");

            _logger.Info("=> Atualizar titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Início do processamento");
            anuidadeEmpresaProfissionalService.AtualizarParcelasAnuidade();
            _logger.Info("=> Atualizar titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Fim do processamento");
        }
    }
}