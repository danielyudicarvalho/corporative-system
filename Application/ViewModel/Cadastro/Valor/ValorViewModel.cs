using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Application.ViewModel.Cadastro.Valor
{
    public class ValorViewModel
    {
        public ValorViewModel()
        {
            Tipos = new List<SelectListItem>();
        }

        [Display(Name = "ID:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int ValorID { get; set; }

        [Display(Name = "Tipo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? TipoID { get; set; }
        public IEnumerable<SelectListItem> Tipos { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Descricao { get; set; }

        [Display(Name = "Ordem:")]
        public int? Ordem { get; set; }
    }
}
