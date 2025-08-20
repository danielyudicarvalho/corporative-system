namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using Entities.Administracao;
    using Architecture;

    public interface IConfiguracaoSistemaRepository : IBaseRepositorio<ConfiguracaoSistema>
    {
        ConfiguracaoSistema ObterConfiguracaoAtiva();
    }
}