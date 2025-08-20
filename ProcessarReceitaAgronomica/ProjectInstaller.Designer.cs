namespace ProcessarReceitaAgronomica
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorProcessarReceitaServico;
        private System.ServiceProcess.ServiceInstaller processarReceita;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.instaladorProcessarReceitaServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.processarReceita = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorInserirAnuidadeConfeaServico
            // 
            this.instaladorProcessarReceitaServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorProcessarReceitaServico.Password = null;
            this.instaladorProcessarReceitaServico.Username = null;
            // 
            // InserirAnuidadesConfea
            // 
            this.processarReceita.Description = "eCrea_ProcessarReceita";
            this.processarReceita.DisplayName = "eCrea_ProcessarReceita";
            this.processarReceita.ServiceName = "eCrea_ProcessarReceita";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladorProcessarReceitaServico, this.processarReceita });
        }

        #endregion
    }
}