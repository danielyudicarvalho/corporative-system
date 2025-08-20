namespace Service.Architecture
{
    public class BaseService
    {
        /// <summary>
        /// Acesso direto aos parâmetros do app.config
        /// </summary>
        internal AppConfig WebConfig => AppConfig.Instancia;
    }
}