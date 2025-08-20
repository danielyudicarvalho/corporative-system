namespace Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo
{
    using Architecture;
    using Entities.Processo.Administrativo.Documento;
    using System.Linq;

    public interface IProcessoAdmDocumentoRepository : IBaseRepositorio<ProcessoAdmDocumento>
    {
        IQueryable<ProcessoAdmDocumento> ObterDocumentosParaDesbloquearAssinatura(int usuarioID);
        bool ProcessoAdmDocumentoPossuiAssinaturasValidasOuCienciasValidas(int processoAdmDocumentoID);
        ProcessoAdmDocumento ObterDocumentoPorCodigoVerificador(string codigoVerificador);
        ProcessoAdmDocumento ObterPorIDeCodigoVerificador(int processoAdmDocumentoID, string codigoVerificador);
        bool ProcessoAdmDocumentoEhTexto(int processoAdmDocumentoID);
        IQueryable<ProcessoAdmDocumento> ObterPorIDDocOuTitulo(string idOuTitulo);
    }
}
