namespace Application.ViewModel.Processo.Administrativo.Documento
{
    using System;
    public class ProcessoAdmLogGeracaoPdfDocumentoViewModel
    {
        public int ProcessoAdmDocumentoID { get; set; }
        public string NomeArquivo { get; set; }
        public bool Selecionado { get; set; }
        public Guid? ArquivoID { get; set; }
    }
}