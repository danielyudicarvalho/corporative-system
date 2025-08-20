namespace Repository.Logic.Modules.IAdministracao
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IAreaRepository : IBaseRepositorio<Area>
    {
        IQueryable<Area> ObterCamarasAtivas();
        IQueryable<Area> ObterAreasAtivas();
    }
}