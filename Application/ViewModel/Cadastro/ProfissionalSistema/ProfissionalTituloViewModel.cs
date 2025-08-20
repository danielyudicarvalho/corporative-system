using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    public class ProfissionalTituloViewModel
    {
        public int InstituicaoCursoID { get; set; }

        [Display(Name = "Atribuição:")]
        [StringLength(156, ErrorMessage = "O campo atribuição aceita no máximo 156 caracteres.")]
        [Required(ErrorMessage = "Informe a atribuição.")]
        public string Atribuicao { get; set; }

        [StringLength(156, ErrorMessage = "O campo restrição aceita no máximo 156 caracteres.")]
        [Display(Name = "Restição:")]
        public string Restricao { get; set; }

        [Display(Name = "É provisório?")]
        public bool EhProvisorio { get; set; }

    }
}