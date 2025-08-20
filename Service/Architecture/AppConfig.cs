namespace Service.Architecture
{
    using System.Collections.Specialized;
    using System.Configuration;


    /// <summary>
    /// Esta classe implementa um Wrapper para acesso ao arquivo de configuração app.config
    /// </summary>
    internal class AppConfig : IAppConfig
    {
        private static AppConfig INSTANCIA = null;
        private static NameValueCollection CONFIGURACAO = null;

        /// <summary>
        /// O singleton do app.config
        /// </summary>
        public static AppConfig Instancia => INSTANCIA ?? (INSTANCIA = new AppConfig(ConfigurationManager.AppSettings));

        /// <summary>
        /// Informa a chave de acesso do wcf confea
        /// </summary>
        public string ChaveDeAcessoProfissionalSistemaService => CONFIGURACAO.Get("ChaveDeAcessoProfissionalSistemaService");

        /// <summary>
        /// Inicializa o singleton do app.config.
        /// </summary>
        private AppConfig(NameValueCollection config)
        {
            CONFIGURACAO = config;
        }
    }
}