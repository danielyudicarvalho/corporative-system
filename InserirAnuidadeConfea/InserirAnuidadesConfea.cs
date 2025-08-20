namespace InserirAnuidadeConfea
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
        private Timer timerInserirAnuidadesConfea;
        private int FrequenciaExecucao => Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds);
        private int ExecutarServicosAposIniciarServico
        {
            get
            {
                DateTime horaMarcada = Parse(ConfigurationManager.AppSettings["HoraExecucao"]);
                if (Now > horaMarcada || Today.DayOfWeek != DayOfWeek.Sunday)
                {
                    //se já passou do horário que deveria executar, executa no horário setado do próximo dia
                    horaMarcada = horaMarcada.AddDays(1);
                    while (horaMarcada.DayOfWeek != DayOfWeek.Sunday)
                    {
                        horaMarcada = horaMarcada.AddDays(1);
                    }
                }
                TimeSpan timeSpan = horaMarcada.Subtract(Now);
                return Convert.ToInt32(timeSpan.TotalMilliseconds);
            }
        }

        public InserirAnuidadesConfea(ILogger logger)
        {
            this.logger = logger;
            InitializeComponent();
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
            timerInserirAnuidadesConfea = new Timer(timerInserirAnuidadesConfea_Tick, null, ExecutarServicosAposIniciarServico, FrequenciaExecucao);
        }

        protected override void OnStop()
        {
            logger.Info("=========> InserirAnuidadesConfea.cs - STOP do serviço");
            timerInserirAnuidadesConfea.Dispose();
        }

        private void timerInserirAnuidadesConfea_Tick(object sender)
        {
            logger.Info("=> Inserir anuidades do confea - Início do processamento");
            new InserirAnuidadesConfeaService(logger).InserirAnuidadesConfea();
            logger.Info("=> Inserir anuidades do confea - Fim do processamento");
        }
    }
}
