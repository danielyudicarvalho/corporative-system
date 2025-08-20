namespace Application.Interfaces.Modules.Administracao
{
    using Architecture;
    using Domain.Logic.Entities.Administracao;

    public interface IConfiguracaoSistemaApplication : IBaseApplication<ConfiguracaoSistema>
    {
        void ObterConfiguracaoAtiva();
    }
}