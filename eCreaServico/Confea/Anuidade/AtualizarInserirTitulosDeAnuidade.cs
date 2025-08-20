namespace eCreaServico.Confea.Anuidade
{
    using System;
    using System.ServiceProcess;
    using System.Threading;
    using System.Configuration;
    using static System.DateTime;
    using Commons.Log;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using eCreaServico.Service.Confea.Anuidade;

    public partial class AtualizarInserirTitulosDeAnuidade : ServiceBase
    {
        private readonly Container _container;
        private ILogger logger;
        private Timer _timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                DateTime horaMarcada = Parse(ConfigurationManager.AppSettings["HoraMarcadaInserirAtualizarAnuidade"]);
                if (Now > horaMarcada)
                {
                    //se já passou do horário que deveria executar, executa no horário setado do próximo dia
                    horaMarcada = horaMarcada.AddDays(1);
                }

                TimeSpan timeSpan = horaMarcada.Subtract(Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public AtualizarInserirTitulosDeAnuidade(Container container)
        {
            InitializeComponent();
            _container = container;
        }

        public void OnDebug()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - START Debug");
                timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional_Tick(null);
                logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - STOP Debug");
            }
        }

        protected override void OnStart(string[] args)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - START do serviço");
                _timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional = new Timer(timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
            }
        }

        protected override void OnStop()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                logger = _container.GetInstance<ILogger>();

                logger.Info("=========> AtualizarInserirTitulosDeAnuidade.cs - STOP do serviço");
                _timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional.Dispose();
            }
        }

        private void timerAtualizarInserirTitulosDeAnuidadeNaTabelaAnuidadeProfissional_Tick(object sender)
        {
            var anuidadeEmpresaProfissionalService = new AnuidadeEmpresaProfissionalService(_container);

            logger.Info("=> Inserir titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Início do processamento");
            anuidadeEmpresaProfissionalService.InserirAnuidades();
            logger.Info("=> Inserir titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Fim do processamento");

            logger.Info("=> Atualizar titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Início do processamento");
            anuidadeEmpresaProfissionalService.AtualizarParcelasAnuidade();
            logger.Info("=> Atualizar titulos de anuidade na tabela AnuidadeProfissional e AnuidadeEmpresa - Fim do processamento");
        }
    }
}
