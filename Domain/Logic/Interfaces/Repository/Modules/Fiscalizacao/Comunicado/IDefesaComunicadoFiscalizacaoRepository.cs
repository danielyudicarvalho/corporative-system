namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Comunicado
{
    using Entities.Fiscalizacao.Comunicado;
    using Architecture;

    public interface IDefesaComunicadoFiscalizacaoRepository : IBaseRepositorio<DefesaComunicadoFiscalizacao>
    {
        DefesaComunicadoFiscalizacao ObterPorID(int defesaRecursoComunicadoFiscalizacaoID);
    }
}