namespace AtualizaProcessoAI
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;
    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instaladorAtualizarDataTermoInicial;
        private ServiceInstaller atualizarDataTermoInicial;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.instaladorAtualizarDataTermoInicial = new ServiceProcessInstaller();
            this.atualizarDataTermoInicial = new ServiceInstaller();
            // 
            // instaladorAtualizarDataTermoInicial
            // 
            this.instaladorAtualizarDataTermoInicial.Account = ServiceAccount.LocalService;
            this.instaladorAtualizarDataTermoInicial.Password = null;
            this.instaladorAtualizarDataTermoInicial.Username = null;

            this.atualizarDataTermoInicial.Description = "eCrea_Atualizar_Processo_AI";
            this.atualizarDataTermoInicial.DisplayName = "eCrea_Atualizar_Processo_AI";
            this.atualizarDataTermoInicial.ServiceName = "eCrea_Atualizar_Processo_AI";

            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new Installer[] {
            this.instaladorAtualizarDataTermoInicial,
            this.atualizarDataTermoInicial});

        }
    }
}