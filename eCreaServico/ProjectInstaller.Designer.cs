namespace eCreaServico
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorecreaServico;
        private System.ServiceProcess.ServiceInstaller InserirAnuidadesConfea;
        private System.ServiceProcess.ServiceInstaller AtualizarInserirTitulosDeAnuidade;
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
            this.instaladorecreaServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.InserirAnuidadesConfea = new System.ServiceProcess.ServiceInstaller();
            this.AtualizarInserirTitulosDeAnuidade = new System.ServiceProcess.ServiceInstaller();
            this.EnviarAnuidadeConfea = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorecreaServico
            // 
            this.instaladorecreaServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorecreaServico.Password = null;
            this.instaladorecreaServico.Username = null;
            // 
            // InserirAnuidadesConfea
            // 
            this.InserirAnuidadesConfea.Description = "eCrea_InserirAnuidadesConfea";
            this.InserirAnuidadesConfea.DisplayName = "eCrea_InserirAnuidadesConfea";
            this.InserirAnuidadesConfea.ServiceName = "InserirAnuidadesConfea";
            // 
            // AtualizarInserirTitulosDeAnuidade
            // 
            this.AtualizarInserirTitulosDeAnuidade.Description = "eCrea_AtualizarInserirTitulosDeAnuidade";
            this.AtualizarInserirTitulosDeAnuidade.DisplayName = "eCrea_AtualizarInserirTitulosDeAnuidade";
            this.AtualizarInserirTitulosDeAnuidade.ServiceName = "AtualizarInserirTitulosDeAnuidade";
            // 
            // EnviarAnuidadeConfea
            // 
            this.EnviarAnuidadeConfea.Description = "eCrea_EnviarAnuidadeConfea";
            this.EnviarAnuidadeConfea.DisplayName = "eCrea_CreaEnviarAnuidadeConfea";
            this.EnviarAnuidadeConfea.ServiceName = "EnviarAnuidadeConfea";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] {
            this.instaladorecreaServico,
            this.InserirAnuidadesConfea,
            this.AtualizarInserirTitulosDeAnuidade,
            this.EnviarAnuidadeConfea});

        }

        #endregion
    }
}