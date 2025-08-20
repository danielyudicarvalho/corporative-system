using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Receituario.Diagnostico
{
    public class DiagnosticoViewModel
    {
        public int CodigoDiagnosticoIagroID { get; set; }

        [Required(ErrorMessage = "Informe o nome do diagnóstico!")]
        [Display(Name = "Nome:")]
        public string Nome { get; set; }
    }
}
