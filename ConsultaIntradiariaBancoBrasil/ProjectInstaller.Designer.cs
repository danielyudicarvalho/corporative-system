namespace ConsultaIntradiariaBancoBrasil
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;

    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instaladoreCreaConsultaIntradiariaBancoBrasil;
        private ServiceInstaller consultaIntradiariaBancoBrasil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.instaladoreCreaConsultaIntradiariaBancoBrasil = new ServiceProcessInstaller();
            this.consultaIntradiariaBancoBrasil = new ServiceInstaller();

            this.instaladoreCreaConsultaIntradiariaBancoBrasil.Account = ServiceAccount.LocalService;
            this.instaladoreCreaConsultaIntradiariaBancoBrasil.Password = null;
            this.instaladoreCreaConsultaIntradiariaBancoBrasil.Username = null;

            this.consultaIntradiariaBancoBrasil.Description = "eCrea_ConsultaIntradiariaBancoBrasil";
            this.consultaIntradiariaBancoBrasil.DisplayName = "eCrea_ConsultaIntradiariaBancoBrasil";
            this.consultaIntradiariaBancoBrasil.ServiceName = "eCrea_ConsultaIntradiariaBancoBrasil";

            this.Installers.AddRange(new Installer[] { this.instaladoreCreaConsultaIntradiariaBancoBrasil, this.consultaIntradiariaBancoBrasil });
        }
    }
}