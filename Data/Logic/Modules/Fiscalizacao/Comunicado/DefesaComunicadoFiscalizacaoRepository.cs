namespace Data.Logic.Modules.Fiscalizacao.Comunicado
{
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Comunicado;
    using Architecture;
    using Context;

    public class DefesaComunicadoFiscalizacaoRepository : BaseRepositorio<DefesaComunicadoFiscalizacao, ECreaContext>, IDefesaComunicadoFiscalizacaoRepository
    {
        public DefesaComunicadoFiscalizacao ObterPorID(int defesaRecursoComunicadoFiscalizacaoID)
        {
            return Obter(x => x.DefesaComunicadoFiscalizacaoID == defesaRecursoComunicadoFiscalizacaoID);
        }
    }
}