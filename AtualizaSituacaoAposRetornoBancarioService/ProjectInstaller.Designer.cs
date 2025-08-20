namespace AtualizaSituacaoAposRetornoBancarioService
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorAtualizaSituacaoServico;
        private System.ServiceProcess.ServiceInstaller atualizaSituacao;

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
            this.instaladorAtualizaSituacaoServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.atualizaSituacao = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorInserirAnuidadeConfeaServico
            // 
            this.instaladorAtualizaSituacaoServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorAtualizaSituacaoServico.Password = null;
            this.instaladorAtualizaSituacaoServico.Username = null;
            // 
            // InserirAnuidadesConfea
            // 
            this.atualizaSituacao.Description = "eCrea_AtualizaSituacao_Apos_RetornoBancario";
            this.atualizaSituacao.DisplayName = "eCrea_AtualizaSituacao_Apos_RetornoBancario";
            this.atualizaSituacao.ServiceName = "eCrea_AtualizaSituacao_Apos_RetornoBancario";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladorAtualizaSituacaoServico, this.atualizaSituacao });
        }

        #endregion
    }
}