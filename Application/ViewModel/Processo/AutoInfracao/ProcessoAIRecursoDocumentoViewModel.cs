namespace Application.ViewModel.Processo.AutoInfracao
{
    using System;

    public class ProcessoAIRecursoDocumentoViewModel
    {
        public int ProcessoAIRecursoDocumentoID { get; set; }
        public int ProcessoAIRecursoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
    }
}