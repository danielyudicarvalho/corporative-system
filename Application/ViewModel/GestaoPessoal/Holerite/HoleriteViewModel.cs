using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.GestaoPessoal.VetorRH;

namespace Application.ViewModel.GestaoPessoal.Holerite
{
    public class HoleriteViewModel
    {
        [Required(ErrorMessage = "Informe a sua senha.")]
        [Display(Name = "Senha:")]
        [StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Selecione o Holerite.")]
        [Display(Name = "Holerite:")]
        public int? Codigo { get; set; }
        public IEnumerable<CodigoCalculoViewModel> Codigos { get; set; }

        [Required(ErrorMessage = "Selecione o Ano.")]
        [Display(Name = "Ano:")]
        public int? Ano { get; set; }
        public List<SelectListItem> Anos { get; set; }

        public void AtribuirAnos(List<int> anos)
        {
            if(anos == null) return;

            Anos = anos.Select(x => new SelectListItem { Text = x.ToString(), Value = x.ToString() }).ToList();
            Ano = anos.Max();
        }

    }
}
