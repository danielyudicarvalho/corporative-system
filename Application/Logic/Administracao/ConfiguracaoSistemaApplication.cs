namespace Application.Logic.Administracao
{
    using Architecture;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using Interfaces.Modules.Administracao;

    public class ConfiguracaoSistemaApplication : BaseApplication<ConfiguracaoSistema>, IConfiguracaoSistemaApplication
    {
        private readonly IConfiguracaoSistemaService configuracaoSistemaService;

        public ConfiguracaoSistemaApplication(IConfiguracaoSistemaService configuracaoSistemaService)
        {
            this.configuracaoSistemaService = configuracaoSistemaService;
        }

        public void ObterConfiguracaoAtiva()
        {
            Entidade = configuracaoSistemaService.ObterConfiguracaoAtiva();
        }
    }
}
