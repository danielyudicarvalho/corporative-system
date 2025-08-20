namespace Data.Logic.Modules.Diaria
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;

    public class DiariaReembolsoRepository : BaseRepositorio<DiariaReembolso, ECreaContext>, IDiariaReembolsoRepository
    {
    }
}