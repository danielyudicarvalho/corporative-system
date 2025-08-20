namespace TransmitirVistoProfissionalAoConfea
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;

    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instaladorTransmitirVistoProfissionalAoConfea;
        private ServiceInstaller transmitirVistoProfissionalAoConfea;
        private const string _nomeServico = "eCrea_Transmitir_Visto_Profissional_Ao_Confea";

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            instaladorTransmitirVistoProfissionalAoConfea = new ServiceProcessInstaller();
            transmitirVistoProfissionalAoConfea = new ServiceInstaller();

            instaladorTransmitirVistoProfissionalAoConfea.Account = ServiceAccount.LocalService;
            instaladorTransmitirVistoProfissionalAoConfea.Password = null;
            instaladorTransmitirVistoProfissionalAoConfea.Username = null;

            transmitirVistoProfissionalAoConfea.Description = _nomeServico;
            transmitirVistoProfissionalAoConfea.DisplayName = _nomeServico;
            transmitirVistoProfissionalAoConfea.ServiceName = _nomeServico;

            Installers.AddRange(new Installer[] {
            instaladorTransmitirVistoProfissionalAoConfea,
            transmitirVistoProfissionalAoConfea});
        }
    }
}