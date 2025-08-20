namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    public class InserirConselheiroSuplenteViewModel : BaseViewModel
    {
        public int ConselheiroID { get; set; }
        public int ProfissionalSistemaEfetivoID { get; set; }

        [Display(Name = "Suplente:")]
        [Required(ErrorMessage = "Informe o suplente.")]
        public int? ProfissionalSistemaSuplenteID { get; set; }
    }
}
