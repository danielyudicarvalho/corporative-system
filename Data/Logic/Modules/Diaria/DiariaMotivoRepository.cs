namespace Data.Logic.Modules.Diaria
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using System.Linq;

    public class DiariaMotivoRepository : BaseRepositorio<DiariaMotivo, ECreaContext>, IDiariaMotivoRepository
    {
        public IQueryable<DiariaMotivo> ObterAtivosPorTipo(ETipoDiariaMotivo tipo)
        {
            return ObterSomente(x => x.TipoMotivoValorID == tipo && x.SituacaoValorID == ESituacaoDiariaMotivo.ATIVO).OrderBy(x => x.Descricao);
        }

        public IQueryable<DiariaMotivo> ObterPorTipoEValorID(ETipoDiariaMotivo tipo, int valorID)
        {
            return ObterSomente(x => x.TipoMotivoValorID == tipo 
                                     && x.ValorID == valorID
                                     && x.SituacaoValorID == ESituacaoDiariaMotivo.ATIVO).OrderBy(x => x.Descricao);
        }
    }
}