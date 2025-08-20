namespace EnviarAnuidadeConfeaServico
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorEnviarAnuidadeConfeaServico;
        private System.ServiceProcess.ServiceInstaller EnviarAnuidadeConfea;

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
            this.instaladorEnviarAnuidadeConfeaServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.EnviarAnuidadeConfea = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorEnviarAnuidadeConfeaServico
            // 
            this.instaladorEnviarAnuidadeConfeaServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorEnviarAnuidadeConfeaServico.Password = null;
            this.instaladorEnviarAnuidadeConfeaServico.Username = null;
            // 
            // EnviarAnuidadeConfea
            // 
            this.EnviarAnuidadeConfea.Description = "eCrea_EnviarAnuidadeConfea";
            this.EnviarAnuidadeConfea.DisplayName = "eCrea_EnviarAnuidadeConfea";
            this.EnviarAnuidadeConfea.ServiceName = "eCrea_EnviarAnuidadeConfea";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladorEnviarAnuidadeConfeaServico, this.EnviarAnuidadeConfea });

        }

        #endregion
    }
}