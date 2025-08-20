namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio
{
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    public interface IUnidadeFederativaRepository : IBaseRepositorio<UnidadeFederativa>
    {
        IQueryable<UnidadeFederativa> ObterPorIDs(List<int> ids);
    }
}
