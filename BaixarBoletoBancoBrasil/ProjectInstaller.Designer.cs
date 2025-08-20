namespace LiquidarBoletoBancoBrasil
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;

    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instaladoreCreaLiquidarBoletoBancoBrasil;
        private ServiceInstaller baixarBoletoBancoBrasil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.instaladoreCreaLiquidarBoletoBancoBrasil = new ServiceProcessInstaller();
            this.baixarBoletoBancoBrasil = new ServiceInstaller();

            this.instaladoreCreaLiquidarBoletoBancoBrasil.Account = ServiceAccount.LocalService;
            this.instaladoreCreaLiquidarBoletoBancoBrasil.Password = null;
            this.instaladoreCreaLiquidarBoletoBancoBrasil.Username = null;

            this.baixarBoletoBancoBrasil.Description = "eCrea_LiquidarBoletoBancoBrasil";
            this.baixarBoletoBancoBrasil.DisplayName = "eCrea_LiquidarBoletoBancoBrasil";
            this.baixarBoletoBancoBrasil.ServiceName = "eCrea_LiquidarBoletoBancoBrasil";

            this.Installers.AddRange(new Installer[] { this.instaladoreCreaLiquidarBoletoBancoBrasil, this.baixarBoletoBancoBrasil });
        }
    }
}