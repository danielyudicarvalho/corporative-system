namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using Architecture;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using Entities.Administracao;
    using System.Linq;

    public interface IConfiguracaoModuloRepository : IBaseRepositorio<ConfiguracaoModulo>
    {
        IQueryable<ConfiguracaoModulo> ObterConfiguracoesAtivasPorModulo(EModulo modulo);
        ConfiguracaoModulo ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo tipo);
    }
}