using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.Curriculo.Inserir
{
    public class IdiomaCurriculoViewModel
    {
        public IdiomaCurriculoViewModel()
        {
            Idiomas = new List<SelectListItem>();
        }

        [Display(Name = "Idioma:")]
        public int? IdiomaID { get; set; }
        public List<SelectListItem> Idiomas { get; set; }

        [Display(Name = "Nível:")]
        public ENivelConhecimentoIdioma? NivelValorID { get; set; }        
    }
}