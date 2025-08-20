using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Receituario.Credencimamento
{
    public class NovoCredenciamentoReceitaAgroViewModel : BaseViewModel
    {
        [Display(Name = "Interessado:")]
        [Required(ErrorMessage = "Informe O Nome ou CPF/CNPJ para pesquisa!")]
        public int? PessoaID { get; set; }
    }
}
