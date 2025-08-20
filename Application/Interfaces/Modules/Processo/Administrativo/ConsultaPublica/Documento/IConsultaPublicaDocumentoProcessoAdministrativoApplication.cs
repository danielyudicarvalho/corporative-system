namespace Application.Interfaces.Modules.Processo.Administrativo.ConsultaPublica.Documento
{
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo.Documento;

    public interface IConsultaPublicaDocumentoProcessoAdministrativoApplication
    {
        ProcessoAdmLogGeracaoPdfViewModel GerarMergeDocumentos(ProcessoAdmLogGeracaoPdfViewModel viewModel, List<ProcessoAdmDocumentoViewModel> documentos, string urlConsultaDocumento);
        ProcessoAdmDocumentoViewModel ObterDocumentoPorCodigoVerificador(string codigoVerificador);
        List<ProcessoAdmDocumentoViewModel> ObterDocumentosProcessoPublicoExternoValidosParaMergePDF(string numeroProtocolo);
        List<ProcessoAdmDocumentoViewModel> ObterDocumentosProcessoPublicoInternoValidosParaMergePDF(string numeroProtocolo, string cpfCnpj);
    }
}