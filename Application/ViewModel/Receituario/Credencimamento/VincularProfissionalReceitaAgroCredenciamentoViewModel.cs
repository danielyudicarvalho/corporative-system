namespace Application.ViewModel.Receituario.Credencimamento
{
    using System.ComponentModel.DataAnnotations;

    public class VincularProfissionalReceitaAgroCredenciamentoViewModel
    {
        public int ReceitaAgroCredenciamentoID { get; set; }

        [Display(Name = "Profissional do Sistema:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProfissionalSistemaID { get; set; }
    }
}