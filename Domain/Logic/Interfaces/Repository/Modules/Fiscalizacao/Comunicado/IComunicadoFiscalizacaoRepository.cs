namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Comunicado
{
    using Entities.Fiscalizacao.Comunicado;
    using Architecture;

    public interface IComunicadoFiscalizacaoRepository : IBaseRepositorio<ComunicadoFiscalizacao>
    {
        ComunicadoFiscalizacao ObterComunicadoPorNumeroProtocoloECpfCnpj(string numeroProtocolo, string cpfCnpj);
    }
}