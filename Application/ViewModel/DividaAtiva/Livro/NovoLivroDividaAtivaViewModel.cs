namespace Application.ViewModel.DividaAtiva.Livro
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class NovoLivroDividaAtivaViewModel : BaseViewModel
    {
        [Display(Name = "Exercício:"),Required(ErrorMessage = "Informe o exercício!")]
        public int? Exercicio { get; set; }
    }
}
