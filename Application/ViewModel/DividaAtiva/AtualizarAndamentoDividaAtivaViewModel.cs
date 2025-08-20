using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.DividaAtiva
{
    public class AndamentoDividaAtivaViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Descrição:")]
        [Required(ErrorMessage = "Informe a Descrição!")]
        public string Descricao { get; set; }
    }
}
