namespace Application.Interfaces.Modules.Administracao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Administracao;
    using System.Collections.Generic;
    using ViewModel.Administracao;

    public interface IConfiguracaoModuloApplication : IBaseApplication<ConfiguracaoModulo>
    {
       List<ConfiguracaoModuloViewModel> ObterConfiguracoesAtivasPorModulo(EModulo modulo);
    }
}