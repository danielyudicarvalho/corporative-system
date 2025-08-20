namespace Data.Logic.Modules.Fiscalizacao.Comunicado
{
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Comunicado;
    using Architecture;
    using Context;

    public class AcaoComunicadoFiscalizacaoRepository : BaseRepositorio<AcaoComunicadoFiscalizacao, ECreaContext>, IAcaoComunicadoFiscalizacaoRepository
    {
        public AcaoComunicadoFiscalizacao ObterPorID(int acaoComunicadoFiscalizacaoID)
        {
            return Obter(x => x.AcaoComunicadoFiscalizacaoID == acaoComunicadoFiscalizacaoID);
        }

        public AcaoComunicadoFiscalizacao ObterPorID(EAcaoComunicadoFiscalizacao acao)
        {
            return ObterPorID((int)acao);
        }
    }
}