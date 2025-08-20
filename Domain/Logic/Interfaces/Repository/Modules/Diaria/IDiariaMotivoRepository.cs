namespace Domain.Logic.Interfaces.Repository.Modules.Diaria
{
    using Architecture;
    using ConstantTypes.Diaria;
    using Entities.Diaria;
    using System.Linq;

    public interface IDiariaMotivoRepository : IBaseRepositorio<DiariaMotivo>
    {
        IQueryable<DiariaMotivo> ObterAtivosPorTipo(ETipoDiariaMotivo tipo);
        IQueryable<DiariaMotivo> ObterPorTipoEValorID(ETipoDiariaMotivo tipo, int valorID);
    }
}