namespace Application.ViewModel.GestaoDocumento.Passo
{
    using Cadastro.Arquivo.Anexo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class Passo1DadosGeDocViewModel : PassoGeDocViewModel
    {
        [Display(Name = "Área:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Serviço:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ServicoID { get; set; }
        public List<SelectListItem> Servicos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres!")]
        public new string Descricao { get; set; }

        [Display(Name = "Documento Original:"), Required(ErrorMessage = "Campo obrigatório!")]
        public NovoAnexoViewModel AnexoOriginal { get; set; }

        [Display(Name = "Documento Para Visualização:"), Required(ErrorMessage = "Campo obrigatório!")]
        public NovoAnexoViewModel AnexoVisualizacao { get; set; }
    }
}