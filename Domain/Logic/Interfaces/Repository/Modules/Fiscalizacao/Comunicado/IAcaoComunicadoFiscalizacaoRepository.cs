namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Comunicado
{
    using ConstantTypes.Fiscalizacao;
    using Entities.Fiscalizacao.Comunicado;
    using Architecture;

    public interface IAcaoComunicadoFiscalizacaoRepository : IBaseRepositorio<AcaoComunicadoFiscalizacao>
    {
        AcaoComunicadoFiscalizacao ObterPorID(int acaoComunicadoFiscalizacaoID);
        AcaoComunicadoFiscalizacao ObterPorID(EAcaoComunicadoFiscalizacao acao);
    }
}