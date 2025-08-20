namespace Application.ViewModel.Cadastro.Cartorio
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class CartorioViewModel : BaseViewModel
    {
        public int CartorioID { get; set; }

        [Display(Name = "Nome:")]
        [Required(ErrorMessage = "Informe o Nome")]
        [MaxLength(200, ErrorMessage = "Máximo 200 caractéres!")]
        public string Nome { get; set; }
    }
}
