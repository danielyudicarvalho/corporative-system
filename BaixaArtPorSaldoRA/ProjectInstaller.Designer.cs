namespace BaixaArtPorSaldoRA
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;

    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller _instaladorBaixaArtPorSaldoReceituarioServico;
        private ServiceInstaller _baixaArtPorSaldoReceituario;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            _instaladorBaixaArtPorSaldoReceituarioServico = new ServiceProcessInstaller();
            _baixaArtPorSaldoReceituario = new ServiceInstaller();

            _instaladorBaixaArtPorSaldoReceituarioServico.Account = ServiceAccount.LocalService;
            _instaladorBaixaArtPorSaldoReceituarioServico.Password = null;
            _instaladorBaixaArtPorSaldoReceituarioServico.Username = null;

            _baixaArtPorSaldoReceituario.Description = "eCrea_BaixaArtPorSaldoReceituario";
            _baixaArtPorSaldoReceituario.DisplayName = "eCrea_BaixaArtPorSaldoReceituario";
            _baixaArtPorSaldoReceituario.ServiceName = "eCrea_BaixaArtPorSaldoReceituario";

            Installers.AddRange(new Installer[] { _instaladorBaixaArtPorSaldoReceituarioServico, _baixaArtPorSaldoReceituario });
        }
    }
}