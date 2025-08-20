namespace BaixarArquivoRetornoCaixa
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorBaixarArquivoRetornoCaixaServico;
        private System.ServiceProcess.ServiceInstaller baixarArquivoRetornoCaixa;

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
            this.instaladorBaixarArquivoRetornoCaixaServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.baixarArquivoRetornoCaixa = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorInserirAnuidadeConfeaServico
            // 
            this.instaladorBaixarArquivoRetornoCaixaServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorBaixarArquivoRetornoCaixaServico.Password = null;
            this.instaladorBaixarArquivoRetornoCaixaServico.Username = null;
            // 
            // InserirAnuidadesConfea
            // 
            this.baixarArquivoRetornoCaixa.Description = "eCrea_BaixarArquivoRetornoCaixa";
            this.baixarArquivoRetornoCaixa.DisplayName = "eCrea_BaixarArquivoRetornoCaixa";
            this.baixarArquivoRetornoCaixa.ServiceName = "eCrea_BaixarArquivoRetornoCaixa";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladorBaixarArquivoRetornoCaixaServico, this.baixarArquivoRetornoCaixa });
        }

        #endregion
    }
}