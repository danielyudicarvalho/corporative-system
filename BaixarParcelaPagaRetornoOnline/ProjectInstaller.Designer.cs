namespace BaixarParcelaPagaAnuidadeRetornoOnline
{
    partial class ProjectInstaller
    {
        private System.ComponentModel.IContainer components = null;
        private System.ServiceProcess.ServiceProcessInstaller instaladorBaixarParcelaPagaAnuidadeRetornoOnlineServico;
        private System.ServiceProcess.ServiceInstaller baixarParcelaPagaAnuidadeRetornoOnline;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.instaladorBaixarParcelaPagaAnuidadeRetornoOnlineServico = new System.ServiceProcess.ServiceProcessInstaller();
            this.baixarParcelaPagaAnuidadeRetornoOnline = new System.ServiceProcess.ServiceInstaller();

            this.instaladorBaixarParcelaPagaAnuidadeRetornoOnlineServico.Account = System.ServiceProcess.ServiceAccount.LocalService;
            this.instaladorBaixarParcelaPagaAnuidadeRetornoOnlineServico.Password = null;
            this.instaladorBaixarParcelaPagaAnuidadeRetornoOnlineServico.Username = null;

            this.baixarParcelaPagaAnuidadeRetornoOnline.Description = "eCrea_BaixarParcelaPagaAnuidadeRetornoOnline";
            this.baixarParcelaPagaAnuidadeRetornoOnline.DisplayName = "eCrea_BaixarParcelaPagaAnuidadeRetornoOnline";
            this.baixarParcelaPagaAnuidadeRetornoOnline.ServiceName = "eCrea_BaixarParcelaPagaAnuidadeRetornoOnline";

            this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.instaladorBaixarParcelaPagaAnuidadeRetornoOnlineServico, this.baixarParcelaPagaAnuidadeRetornoOnline });
        }
    }
}