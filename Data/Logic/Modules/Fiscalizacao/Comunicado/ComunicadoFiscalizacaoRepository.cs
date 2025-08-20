namespace Data.Logic.Modules.Fiscalizacao.Comunicado
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Comunicado;

    public class ComunicadoFiscalizacaoRepository : BaseRepositorio<ComunicadoFiscalizacao, ECreaContext>, IComunicadoFiscalizacaoRepository
    {
        public ComunicadoFiscalizacao ObterComunicadoPorNumeroProtocoloECpfCnpj(string numeroProtocolo, string cpfCnpj)
        {
            return Obter(x => x.Protocolo.NumeroProtocolo == numeroProtocolo && x.CpfCnpj == cpfCnpj);
        }
    }
}