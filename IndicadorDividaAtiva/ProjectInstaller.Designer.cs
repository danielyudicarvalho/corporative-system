namespace IndicadorDividaAtiva
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;
    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instalador;
        private ServiceInstaller processarIndicadorDividaAtiva;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.instalador = new ServiceProcessInstaller();
            this.processarIndicadorDividaAtiva = new ServiceInstaller();
            // 
            // instaladorProcessarIndicadorDividaAtiva
            // 
            this.instalador.Account = ServiceAccount.LocalService;
            this.instalador.Password = null;
            this.instalador.Username = null;
            this.instalador.AfterInstall += new System.Configuration.Install.InstallEventHandler(this.instaladorProcessarIndicadorDividaAtiva_AfterInstall);
            // 
            // processarIndicadorDividaAtiva
            // 
            this.processarIndicadorDividaAtiva.Description = "eCrea_Processa_Indicador_Divida_Ativa";
            this.processarIndicadorDividaAtiva.DisplayName = "eCrea_Processa_Indicador_Divida_Ativa";
            this.processarIndicadorDividaAtiva.ServiceName = "eCrea_Processa_Indicador_Divida_Ativa";
            this.processarIndicadorDividaAtiva.AfterInstall += new System.Configuration.Install.InstallEventHandler(this.processarIndicadorDividaAtiva_AfterInstall);
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new Installer[] {
            this.instalador,
            this.processarIndicadorDividaAtiva});

        }
    }
}