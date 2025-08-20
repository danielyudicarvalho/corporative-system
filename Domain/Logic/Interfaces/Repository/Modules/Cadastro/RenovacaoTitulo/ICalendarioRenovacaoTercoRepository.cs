namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo
{
    using System.Linq;
    using Architecture;
    using Entities.Cadastro.RenovacaoTerco;

    public interface ICalendarioRenovacaoTercoRepository : IBaseRepositorio<CalendarioRenovacaoTerco>
    {
        IQueryable<CalendarioRenovacaoTerco> ObterPeriodoDeMandatoValidos();

        IQueryable<CalendarioRenovacaoTerco> ObterCalendariosPorProfissionalID(int profissionalID);
    }
}