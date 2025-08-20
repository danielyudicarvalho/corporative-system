namespace AtualizarRNPProfissional
{
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.ServiceProcess;
    partial class ProjectInstaller
    {
        private IContainer components = null;
        private ServiceProcessInstaller instaladorAtualizarRNPProfissional;
        private ServiceInstaller atualizarRNPProfissional;
        private readonly string nomeServico = "eCrea_Atualizar_RNP_Profissional";

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            instaladorAtualizarRNPProfissional = new ServiceProcessInstaller();
            atualizarRNPProfissional = new ServiceInstaller();

            instaladorAtualizarRNPProfissional.Account = ServiceAccount.LocalService;
            instaladorAtualizarRNPProfissional.Password = null;
            instaladorAtualizarRNPProfissional.Username = null;

            atualizarRNPProfissional.Description = nomeServico;
            atualizarRNPProfissional.DisplayName = nomeServico;
            atualizarRNPProfissional.ServiceName = nomeServico;

            Installers.AddRange(new Installer[] {
            instaladorAtualizarRNPProfissional,
            atualizarRNPProfissional});
        }
    }
}