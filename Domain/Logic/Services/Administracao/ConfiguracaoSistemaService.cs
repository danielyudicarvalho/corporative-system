namespace Domain.Logic.Services.Administracao
{
    using Architecture;
    using Commons.Util;
    using Entities.Administracao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Service.Modules.Administracao;

    public class ConfiguracaoSistemaService : BaseService<ConfiguracaoSistema>, IConfiguracaoSistemaService
    {
        private new readonly IConfiguracaoSistemaRepository _repository;

        public ConfiguracaoSistemaService(IConfiguracaoSistemaRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public ConfiguracaoSistema ObterConfiguracaoAtiva()
        {
            var configuracaoSistema = _repository.ObterConfiguracaoAtiva();
            if (configuracaoSistema != null) return configuracaoSistema;

            configuracaoSistema = new ConfiguracaoSistema { EhValido = false };
            configuracaoSistema.AdicionarMensagem("Não foi encontrada configuração ativa no sistema!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            return configuracaoSistema;
        }
    }
}