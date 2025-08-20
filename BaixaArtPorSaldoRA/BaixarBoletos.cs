namespace BaixaArtPorSaldoRA
{
    using Commons.Log;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Configuration;
    using System.ServiceProcess;
    using System.Threading;
    using static System.DateTime;

    public partial class BaixarBoletos : ServiceBase
    {
        private Timer _timerBaixarBoletos;
        private readonly Container _container;

        public BaixarBoletos(Container container)
        {
            _container = container;
            InitializeComponent();
        }

        public void OnDebug()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var logger = _container.GetInstance<ILogger>();

                logger.Info("=========> Baixar Boletos Por Saldo RA - START");
                TimerTick(null);
                logger.Info("=========> Baixar Boletos Por Saldo RA - STOP");
            }
        }

        protected override void OnStart(string[] args)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var logger = _container.GetInstance<ILogger>();

                logger.Info("=========> Baixar Boletos Por Saldo RA - START");
                _timerBaixarBoletos = new Timer(TimerTick, null, ExecutarServicosAposIniciarServico(), Convert.ToInt32(TimeSpan.FromHours(24).TotalMilliseconds));
            }
        }

        protected override void OnStop()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var logger = _container.GetInstance<ILogger>();

                logger.Info("=========> Baixar Boletos Por Saldo RA - STOP");
                _timerBaixarBoletos.Dispose();
            }
        }

        private void TimerTick(object sender)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var logger = _container.GetInstance<ILogger>();

                logger.Info("=========> Baixar Boletos Por Saldo RA - Início do processamento");

                var baixarBoletosService = new BaixarBoletosService(_container, ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"]);
                baixarBoletosService.Transmitir();

                logger.Info("=========> Baixar Boletos Por Saldo RA - Fim do processamento");
            }
        }
        private int ExecutarServicosAposIniciarServico()
        {
            var horaMarcada = Parse(ConfigurationManager.AppSettings["HoraExecucao"]);
            if (Now > horaMarcada) horaMarcada = horaMarcada.AddDays(1);

            var timeSpan = horaMarcada.Subtract(Now);
            return Convert.ToInt32(timeSpan.TotalMilliseconds);
        }
    }
}