using eCreaServico.Service.Confea.Anuidade.Interface;

namespace eCreaServico.Confea.Anuidade
{
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using Commons.Log;
    using static System.DateTime;

    partial class InserirAnuidadesConfea : ServiceBase
    {
        private readonly ILogger logger;
        private readonly IInserirAnuidadesConfeaService inserirAnuidadesConfeaService;
        private Timer timerInserirAnuidadesConfea;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private string chaveDeAcessoConfea => ConfigurationManager.AppSettings["ChaveDeAcessoConfea"];

        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                DateTime horaMarcada = Parse(ConfigurationManager.AppSettings["HoraMarcadaEnviarObterAnuidadeConfea"]);
                if (Now > horaMarcada)
                {
                    //se já passou do horário que deveria executar, executa no horário setado do próximo dia
                    horaMarcada = horaMarcada.AddDays(1);
                }

                TimeSpan timeSpan = horaMarcada.Subtract(Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public InserirAnuidadesConfea(IInserirAnuidadesConfeaService inserirAnuidadesConfeaService, ILogger logger)
        {
            InitializeComponent();
            this.logger = logger;
            this.inserirAnuidadesConfeaService = inserirAnuidadesConfeaService;
        }

        public void OnDebug()
        {
            logger.Info("=========> InserirAnuidadesConfea.cs - START Debug");
            timerInserirAnuidadesConfea_Tick(null);
            logger.Info("=========> InserirAnuidadesConfea.cs - STOP Debug");
        }

        protected override void OnStart(string[] args)
        {
            logger.Info("=========> InserirAnuidadesConfea.cs - START do serviço");
            timerInserirAnuidadesConfea = new Timer(timerInserirAnuidadesConfea_Tick, null,
                ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> InserirAnuidadesConfea.cs - STOP do serviço");
            timerInserirAnuidadesConfea.Dispose();
        }

        private void timerInserirAnuidadesConfea_Tick(object sender)
        {
            logger.Info("=> Inserir anuidades do confea - Início do processamento");
            inserirAnuidadesConfeaService.InserirAnuidadesConfea(chaveDeAcessoConfea);
            logger.Info("=> Inserir anuidades do confea - Fim do processamento");
        }
    }
}
