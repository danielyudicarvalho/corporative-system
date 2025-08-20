namespace Domain.Logic.Interfaces.Service.Modules.Administracao
{
    using Entities.Administracao;
    using Architecture;

    public interface IConfiguracaoSistemaService : IBaseService<ConfiguracaoSistema>
    {
        ConfiguracaoSistema ObterConfiguracaoAtiva();
    }
}