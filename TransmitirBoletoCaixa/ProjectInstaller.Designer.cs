namespace TransmitirBoletoCaixa
{
    partial class ProjectInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorTransmitirBoletoServico;
        private System.ServiceProcess.ServiceInstaller transmitirBoletoInstituicaoFinanceira;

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
            this.instaladorTransmitirBoletoServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.transmitirBoletoInstituicaoFinanceira = new System.ServiceProcess.ServiceInstaller();
            // 
            // instaladorTransmitirBoletoServico
            // 
            this.instaladorTransmitirBoletoServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorTransmitirBoletoServico.Password = null;
            this.instaladorTransmitirBoletoServico.Username = null;
            // 
            // transmitirBoletoInstituicaoFinanceira
            // 
            this.transmitirBoletoInstituicaoFinanceira.Description = "eCrea_TransmitirBoletoInstituicaoFinanceira";
            this.transmitirBoletoInstituicaoFinanceira.DisplayName = "eCrea_TransmitirBoletoInstituicaoFinanceira";
            this.transmitirBoletoInstituicaoFinanceira.ServiceName = "eCrea_TransmitirBoletoInstituicaoFinanceira";
            // 
            // ProjectInstaller
            // 
            this.Installers.AddRange(new System.Configuration.Install.Installer[] {
            this.instaladorTransmitirBoletoServico,
            this.transmitirBoletoInstituicaoFinanceira});

        }

        #endregion
    }
}