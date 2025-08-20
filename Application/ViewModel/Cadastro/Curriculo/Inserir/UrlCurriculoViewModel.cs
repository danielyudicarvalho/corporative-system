using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Curriculo.Inserir
{
    public class UrlCurriculoViewModel
    {
        [Display(Name = "Link:*")]
        public string Url { get; set; }        
    }
}