namespace Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo
{
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Architecture;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Poco.Processo.Administrativo;

    public interface ICienciaDocumentoProcessoAdministrativoService : IBaseService<ProcessoAdministrativo>
    {
        ProcessoAdmDocumento ValidarParaSolicitarCiencia(int processoAdmDocumentoID, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumento SolicitarCiencia(SolicitarCienciaDocumentoProcessoAdmPoco solicitarCiencia, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumentoCiencia DarCiencia(ProcessoAdmDocumentoCiencia processoAdmDocumentoCiencia, string senha, UsuarioLogado usuarioLogado);
        ProcessoAdmDocumentoCiencia ExcluirCiencia(int processoAdmDocumentoCienciaID, UsuarioLogado usuarioLogado);
    }
}