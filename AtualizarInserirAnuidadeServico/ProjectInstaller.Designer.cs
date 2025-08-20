namespace AtualizarInserirAnuidadeServico
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorAtualizarInserirAnuidadeServico;
        private System.ServiceProcess.ServiceInstaller AtualizarInserirTitulosDeAnuidade;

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
            this.instaladorAtualizarInserirAnuidadeServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.AtualizarInserirTitulosDeAnuidade = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorAtualizarInserirAnuidadeServico
            // 
            this.instaladorAtualizarInserirAnuidadeServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorAtualizarInserirAnuidadeServico.Password = null;
            this.instaladorAtualizarInserirAnuidadeServico.Username = null;
            // 
            // AtualizarInserirTitulosDeAnuidade
            // 
            this.AtualizarInserirTitulosDeAnuidade.Description = "eCrea_AtualizarInserirTitulosDeAnuidade";
            this.AtualizarInserirTitulosDeAnuidade.DisplayName = "eCrea_AtualizarInserirTitulosDeAnuidade";
            this.AtualizarInserirTitulosDeAnuidade.ServiceName = "eCrea_AtualizarInserirTitulosDeAnuidade";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladorAtualizarInserirAnuidadeServico, this.AtualizarInserirTitulosDeAnuidade });

        }

        #endregion
    }
}