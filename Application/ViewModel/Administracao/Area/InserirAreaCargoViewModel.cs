namespace Application.ViewModel.Administracao.Area
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    public class InserirAreaCargoViewModel : BaseViewModel
    {
        public int AreaID { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? CargoID { get; set; }

        [Display(Name = "Quantidade Máxima:"), Required(ErrorMessage = "Campo obrigatório!")]
        [Range(1,15,ErrorMessage = "A {0} de cargos para Área deve estar entre {1} a {2}!")]
        public int? QtdMaximaCargo { get; set; }

        [Display(Name = "Cargo pai:")]
        public int? CargoPaiID { get; set; }
    }
}
