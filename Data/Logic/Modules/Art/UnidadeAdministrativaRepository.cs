namespace Data.Logic.Modules.Art
{
    using System.Linq;
    using Domain.Logic.ConstantTypes.Art;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    public class UnidadeAdministrativaRepository : BaseRepositorio<UnidadeAdministrativa,ECreaContext>, IUnidadeAdministrativaRepository
    {
        public IQueryable<UnidadeAdministrativa> ObterPorTipoAdministracao(int tipoAdministracaoValorID)
        {
            return ObterPorTipoAdministracao((ETipoAdministracao) tipoAdministracaoValorID);
        }
        public IQueryable<UnidadeAdministrativa> ObterPorTipoAdministracao(ETipoAdministracao tipoAdministracaoValorID)
        {
            return ObterSomente(x => x.TipoAdministracaoValorID == tipoAdministracaoValorID).OrderBy(x => x.Descricao);
        }
    }
}
