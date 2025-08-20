namespace IndicadorDividaAtiva
{
    using System.ComponentModel;
    using System.Configuration.Install;

    [RunInstaller(true)]
    public partial class ProjectInstaller : Installer
    {
        public ProjectInstaller()
        {
            InitializeComponent();
        }

        private void processarIndicadorDividaAtiva_AfterInstall(object sender, InstallEventArgs e)
        {

        }

        private void instaladorProcessarIndicadorDividaAtiva_AfterInstall(object sender, InstallEventArgs e)
        {

        }
    }
}