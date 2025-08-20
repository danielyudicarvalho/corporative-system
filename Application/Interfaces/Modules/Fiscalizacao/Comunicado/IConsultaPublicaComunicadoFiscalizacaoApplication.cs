namespace Application.Interfaces.Modules.Fiscalizacao.Comunicado
{
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;

    public interface IConsultaPublicaComunicadoFiscalizacaoApplication : IBaseConsultaApplication<ConsultaComunicadoFiscalizacao>
    {
        void ObterComunicadoPorNumeroProtocoloECpfCnpj();
    }
}