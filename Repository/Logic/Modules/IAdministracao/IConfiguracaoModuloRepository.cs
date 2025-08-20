namespace Repository.Logic.Modules.IAdministracao
{
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IConfiguracaoModuloRepository : IBaseRepositorio<ConfiguracaoModulo>
    {
        IQueryable<ConfiguracaoModulo> ObterConfiguracoesAtivasPorModulo(EModulo modulo);
        ConfiguracaoModulo ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo tipo);
    }
}