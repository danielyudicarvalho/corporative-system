namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Domain.Logic.ConstantTypes.Art;
    using System.Linq;
    using Domain.Logic.Entities.Art;
    using Architecture;
    public interface IUnidadeAdministrativaRepository :IBaseRepositorio<UnidadeAdministrativa>
    {
        IQueryable<UnidadeAdministrativa> ObterPorTipoAdministracao(int tipoAdministracaoValorID);
        IQueryable<UnidadeAdministrativa> ObterPorTipoAdministracao(ETipoAdministracao tipoAdministracaoValorID);
    }
}
