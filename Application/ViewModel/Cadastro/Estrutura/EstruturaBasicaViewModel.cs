using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;

namespace Application.ViewModel.Cadastro.Estrutura
{
    public class EstruturaBasicaViewModel : BaseViewModel
    {
        public int EstruturaBasicaID { get; set; }

        [Display(Name = "Área:")]
        [Required(ErrorMessage = "Informe a área!")]
        public int? AreaID { get; set; }
        public IList<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Calendário:")]
        [Required(ErrorMessage = "Informe o calendário!")]
        public int CalendarioID { get; set; }
        public IList<SelectListItem> Calendarios { get; set; } = new List<SelectListItem>();
    }
}
