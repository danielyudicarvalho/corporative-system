namespace CopiarJsonArtNacional
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladoreCreaArquivoJson;
        private System.ServiceProcess.ServiceInstaller CopiarArquivoJson;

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
            this.instaladoreCreaArquivoJson = new System.ServiceProcess.ServiceProcessInstaller();
            this.CopiarArquivoJson = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladoreCreaArquivoJson
            // 
            this.instaladoreCreaArquivoJson.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladoreCreaArquivoJson.Password = null;
            this.instaladoreCreaArquivoJson.Username = null;
            // 
            // GerarArquivoJson
            // 
            this.CopiarArquivoJson.Description = "eCrea_CopiarArquivoJsonArtConfea";
            this.CopiarArquivoJson.DisplayName = "eCrea_CopiarArquivoJsonArtConfea";
            this.CopiarArquivoJson.ServiceName = "eCrea_CopiarArquivoJsonArtConfea";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladoreCreaArquivoJson, this.CopiarArquivoJson });

        }

        #endregion
    }
}