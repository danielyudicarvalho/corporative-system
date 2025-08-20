namespace Application.ViewModel.Diaria.Autorizador
{
    using Base;
    using System.ComponentModel.DataAnnotations;

    public class InserirDiariaAutorizadorViewModel : BaseViewModel
    {
        [Display(Name = "Cargo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? CargoID { get; set; }
    }
}