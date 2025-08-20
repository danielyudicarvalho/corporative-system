namespace Data.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using System.Linq;
    using static System.DateTime;

    public class CalendarioRenovacaoTercoRepository : BaseRepositorio<CalendarioRenovacaoTerco, ECreaContext>, ICalendarioRenovacaoTercoRepository
    {
        public IQueryable<CalendarioRenovacaoTerco> ObterCalendariosPorProfissionalID(int profissionalID)
        {
            return ObterSomente(c=>c.SituacaoValorID == ESituacaoCalendarioRenovacaoTerco.ATIVO && c.Titulos.Any(t=>t.ProfissionalSistemaID == profissionalID));
        }

        public IQueryable<CalendarioRenovacaoTerco> ObterPeriodoDeMandatoValidos()
        {
            return ObterSomente(x => x.TipoOpcaoValorID == ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE && x.SituacaoValorID == ESituacaoCalendarioRenovacaoTerco.ATIVO && x.DataFimMandato >= Today);
        }
    }
}