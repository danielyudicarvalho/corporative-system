namespace AtualizarPagamentoRecuperacaoCredito
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorAtualizaPagamentoServico;
        private System.ServiceProcess.ServiceInstaller atualizaPagamento;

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
            this.instaladorAtualizaPagamentoServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.atualizaPagamento = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorAtualizaPagamentoServico
            // 
            this.instaladorAtualizaPagamentoServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorAtualizaPagamentoServico.Password = null;
            this.instaladorAtualizaPagamentoServico.Username = null;
            // 
            // atualizaPagamento
            // 
            this.atualizaPagamento.Description = "eCrea_AtualizaPagamento_Recuperacao_Credito";
            this.atualizaPagamento.DisplayName = "eCrea_AtualizaPagamento_Recuperacao_Credito";
            this.atualizaPagamento.ServiceName = "eCrea_AtualizaPagamento_Recuperacao_Credito";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] {
            this.instaladorAtualizaPagamentoServico,
            this.atualizaPagamento});

        }

        #endregion
    }
}