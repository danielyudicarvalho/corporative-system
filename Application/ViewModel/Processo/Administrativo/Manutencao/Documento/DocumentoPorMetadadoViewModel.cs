namespace Application.ViewModel.Processo.Administrativo.Manutencao.Documento
{
    using System.Collections.Generic;
    using ViewModel.Cadastro.Arquivo.Documento;

    public class DocumentoPorMetadadoViewModel
    {
        public int DocumentoID { get; set; }
        public string Descricao { get; set; }

        public List<DocumentoServicoViewModel> Servicos { get; set; } = new List<DocumentoServicoViewModel>();
        public List<MetadadoDocumentoPorMetadadoViewModel> Metadados { get; set; } = new List<MetadadoDocumentoPorMetadadoViewModel>();
    }
}