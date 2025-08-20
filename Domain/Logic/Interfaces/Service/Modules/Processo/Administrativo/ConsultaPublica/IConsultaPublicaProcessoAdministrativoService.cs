namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ConsultaPublica
{
    using Architecture;
    using Entities.Processo.Administrativo;

    public interface IConsultaPublicaProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdministrativo ConsultaProcessoPublicoExterno(string numeroProtocolo);
        ProcessoAdministrativo ConsultaProcessoPublicoInterno(string numeroProtocolo, string cpfCnpj);
        ProcessoAdministrativo ObterPorNumeroProtocoloTipoPublicacao(string numeroProtocolo);
    }
}