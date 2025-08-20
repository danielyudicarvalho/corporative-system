namespace Application.Interfaces.Modules.Processo.Administrativo
{
    using Architecture;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System.Collections.Generic;
    using ViewModel.Processo.Administrativo.Documento;

    public interface IProcessoAdmLogGeracaoPdfApplication : IBaseApplication<ProcessoAdmLogGeracaoPdf>
    {
        ProcessoAdmLogGeracaoPdfViewModel ValidarParaGerarPdfDoProcesso(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        ProcessoAdmLogGeracaoPdfViewModel ObterDocumentosAtivosPorVolume(int processoAdministrativoID, int processoAdmVolumeID, UsuarioLogado usuarioLogado);
        ProcessoAdmLogGeracaoPdfViewModel GerarLogGeracaoPdf(ProcessoAdmLogGeracaoPdfViewModel viewModel, string urlConsultaDocumento, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioCapaProcesso(List<int> documentos, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioHistoricoProcesso(int processoAdministrativoID);
        bool ProcessoAdmDocumentoPossuiAssinaturasValidasOuCienciasValidas(int processoAdmDocumentoID);
        bool ProcessoAdmDocumentoEhTexto(int processoAdmDocumentoID);
        EmissorDeRelatorio EmitirRelatorioAssinaturasCienciasDocumento(int processoAdmDocumentoID);
        EmissorDeRelatorio EmitirRelatorioProcessoAdmDocumentoTexto(int processoAdmDocumentoID);
        ProcessoAdmLogGeracaoPdfViewModel MergeDoPDf(ProcessoAdmLogGeracaoPdfViewModel viewModel, List<DocumentoPdf> documentos, string urlConsultaDocumento);
    }
}