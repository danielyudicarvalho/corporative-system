namespace Application.ViewModel.Processo.Administrativo.Manutencao.Documento
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaConsultaDocumentoPorMetadadoViewModel : BaseViewModel
    {
        [Display(Name = "Documento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? DocumentoID { get; set; }

        [Display(Name = "Área/Serviço:")]
        public int? ServicoID { get; set; }

        public string DocumentoStr { get; set; }
        public DocumentoPorMetadadoViewModel Documento { get; set; }
        public List<ResultadoConsultaConsultaDocumentoPorMetadadoViewModel> Documentos { get; set; } = new List<ResultadoConsultaConsultaDocumentoPorMetadadoViewModel>();
    }
}