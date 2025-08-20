namespace AtualizaProcessoAdm
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;
    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instaladorAtualizarProcessoAdm;
        private ServiceInstaller criarVolume;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.instaladorAtualizarProcessoAdm = new ServiceProcessInstaller();
            this.criarVolume = new ServiceInstaller();
            // 
            // instaladorAtualizarDataTermoInicial
            // 
            this.instaladorAtualizarProcessoAdm.Account = ServiceAccount.LocalService;
            this.instaladorAtualizarProcessoAdm.Password = null;
            this.instaladorAtualizarProcessoAdm.Username = null;

            this.criarVolume.Description = "eCrea_Atualizar_Processo_Adm";
            this.criarVolume.DisplayName = "eCrea_Atualizar_Processo_Adm";
            this.criarVolume.ServiceName = "eCrea_Atualizar_Processo_Adm";

            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new Installer[] {
            this.instaladorAtualizarProcessoAdm,
            this.criarVolume});

        }
    }
}