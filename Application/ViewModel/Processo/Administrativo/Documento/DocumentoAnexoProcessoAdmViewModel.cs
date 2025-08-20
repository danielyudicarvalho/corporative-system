namespace Application.ViewModel.Processo.Administrativo.Documento
{
    using Cadastro.Arquivo.Anexo;
    using Cadastro.Arquivo.Documento;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class DocumentoAnexoProcessoAdmViewModel
    {
        public DocumentoAnexoProcessoAdmViewModel() { }

        public DocumentoAnexoProcessoAdmViewModel(DocumentoViewModel documentoViewModel)
        {
            DocumentoID = documentoViewModel.DocumentoID;

            foreach (var metadadoView in documentoViewModel.Metadados)
                Metadados.Add(new ProcessoAdmDocumentoMetadadoViewModel(metadadoView));
        }

        public int ProcessoAdministrativoID { get; set; }
        public int ServicoID { get; set; }
        public int? SumarioAnexoID { get; set; }

        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Tipo Documento:"), Required(ErrorMessage = "Informe o tipo do documento!")]
        public int? DocumentoID { get; set; }

        [Display(Name = "Nome Documento:"), Required(ErrorMessage = "Informe o nome do documento!"), StringLength(100, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres.")]
        public string Titulo { get; set; }

        public List<SelectListItem> Documentos { get; set; } = new List<SelectListItem>();
        public NovoAnexoViewModel Anexo { get; set; }
        public List<ProcessoAdmDocumentoMetadadoViewModel> Metadados { get; set; } = new List<ProcessoAdmDocumentoMetadadoViewModel>();

        public void ConfigurarMetadados(DocumentoViewModel documentoViewModel)
        {
            if (documentoViewModel?.Metadados == null) return;

            Metadados.ToList().ForEach(metadado => metadado.Metadado = documentoViewModel.Metadados.FirstOrDefault(x => x.MetadadoID == metadado.MetadadoID));
        }
    }
}