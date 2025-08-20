namespace Data.Logic.Modules.Cadastro.Municipio
{
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    public class UnidadeFederativaRepository : BaseRepositorio<UnidadeFederativa,ECreaContext>, IUnidadeFederativaRepository
    {
        public IQueryable<UnidadeFederativa> ObterPorIDs(List<int> ids)
        {
            return ObterSomente(x => ids.Contains(x.UnidadeFederativaID));
        }
    }
}
