namespace Application.ViewModel.Processo.Administrativo.Visualizar
{
    using Documento;

    public class VisualizarProcessoAdmHistoricoDocumentoViewModel
    {
        public int ProcessoAdmHistoricoDocumentoID { get; set; }
        public int ProcessoAdmHistoricoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int ProcessoAdmDocumentoAnexadoID { get; set; }

        public ProcessoAdmDocumentoViewModel Documento { get; set; }
        public ProcessoAdmDocumentoViewModel DocumentoAnexado { get; set; }
    }
}