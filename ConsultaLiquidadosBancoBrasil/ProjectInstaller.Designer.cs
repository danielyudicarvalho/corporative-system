namespace ConsultaLiquidadosBancoBrasil
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;

    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instaladoreCreaConsultaLiquidadosBancoBrasil;
        private ServiceInstaller consultaLiquidadosBancoBrasil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.instaladoreCreaConsultaLiquidadosBancoBrasil = new ServiceProcessInstaller();
            this.consultaLiquidadosBancoBrasil = new ServiceInstaller();

            this.instaladoreCreaConsultaLiquidadosBancoBrasil.Account = ServiceAccount.LocalService;
            this.instaladoreCreaConsultaLiquidadosBancoBrasil.Password = null;
            this.instaladoreCreaConsultaLiquidadosBancoBrasil.Username = null;

            this.consultaLiquidadosBancoBrasil.Description = "eCrea_ConsultaLiquidadosBancoBrasil";
            this.consultaLiquidadosBancoBrasil.DisplayName = "eCrea_ConsultaLiquidadosBancoBrasil";
            this.consultaLiquidadosBancoBrasil.ServiceName = "eCrea_ConsultaLiquidadosBancoBrasil";

            this.Installers.AddRange(new Installer[] { this.instaladoreCreaConsultaLiquidadosBancoBrasil, this.consultaLiquidadosBancoBrasil });
        }
    }
}