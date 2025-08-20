namespace Data.Logic.Modules.Financeiro
{
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using Domain.Logic.ConstantTypes;

    public class GuiaRepository : BaseRepositorio<Guia, ECreaContext>, IGuiaRepository
    {
        public IQueryable<Guia> ObterGuiasAtivasPorNumeroDeParcelaETituloID(int numeroParcela, int tituloID)
        {
            return ObterSomente(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.NumeroParcela == numeroParcela && g.TituloID == tituloID);
        }
    }
}