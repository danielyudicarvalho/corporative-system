namespace EnviarAnuidadeConfeaServico
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorInserirAnuidadeConfeaServico;
        private System.ServiceProcess.ServiceInstaller InserirAnuidadesConfea;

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
            this.instaladorInserirAnuidadeConfeaServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.InserirAnuidadesConfea = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorInserirAnuidadeConfeaServico
            // 
            this.instaladorInserirAnuidadeConfeaServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorInserirAnuidadeConfeaServico.Password = null;
            this.instaladorInserirAnuidadeConfeaServico.Username = null;
            // 
            // InserirAnuidadesConfea
            // 
            this.InserirAnuidadesConfea.Description = "eCrea_InserirAnuidadesConfea";
            this.InserirAnuidadesConfea.DisplayName = "eCrea_InserirAnuidadesConfea";
            this.InserirAnuidadesConfea.ServiceName = "eCrea_InserirAnuidadesConfea";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladorInserirAnuidadeConfeaServico, this.InserirAnuidadesConfea });

        }

        #endregion
    }
}