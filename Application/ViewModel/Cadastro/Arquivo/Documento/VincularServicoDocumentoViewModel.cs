namespace Application.ViewModel.Cadastro.Arquivo.Documento
{
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class VincularServicoDocumentoViewModel : BaseViewModel
    {
        public int DocumentoID { get; set; }
        public DocumentoViewModel Documento { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? AreaID { get; set; }

        [Display(Name = "Serviço:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? ServicoID { get; set; }
    }
}