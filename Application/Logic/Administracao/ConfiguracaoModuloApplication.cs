namespace Application.Logic.Administracao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao;
    using System.Collections.Generic;
    using ViewModel.Administracao;

    public class ConfiguracaoModuloApplication : BaseApplication<ConfiguracaoModulo>, IConfiguracaoModuloApplication
    {
        private readonly IConfiguracaoModuloRepository _repository;

        public ConfiguracaoModuloApplication(IConfiguracaoModuloRepository repository)
        {
            _repository = repository;
        }

        public List<ConfiguracaoModuloViewModel> ObterConfiguracoesAtivasPorModulo(EModulo modulo)
        {
            return Mapper.Map<List<ConfiguracaoModuloViewModel>>(_repository.ObterConfiguracoesAtivasPorModulo(modulo));
        }
    }
}