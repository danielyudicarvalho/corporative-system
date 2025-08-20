namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Comunicado
{
    using Entities.Fiscalizacao.Comunicado;
    using Architecture;

    public interface IComunicadoFiscalizacaoService : IBaseService<ComunicadoFiscalizacao>
    {
        void ObterComunicadoPorNumeroProtocoloECpfCnpj(ConsultaComunicadoFiscalizacao consultaComunicadoFiscalizacao);
    }
}