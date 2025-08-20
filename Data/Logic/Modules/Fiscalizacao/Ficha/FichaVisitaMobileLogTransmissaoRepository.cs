namespace Data.Logic.Modules.Fiscalizacao.Ficha
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;

    public class FichaVisitaMobileLogTransmissaoRepository : BaseRepositorio<FichaVisitaMobileLogTransmissao, ECreaContext>, IFichaVisitaMobileLogTransmissaoRepository
    {
    }
}