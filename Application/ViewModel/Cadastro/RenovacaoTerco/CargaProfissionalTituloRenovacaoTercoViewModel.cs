using System;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.RenovacaoTerco
{
    public class CargaProfissionalTituloRenovacaoTercoViewModel
    {
        [Required(ErrorMessage = "Informe a data limite para o Pagamento da Anuidade!")]
        [Display(Name = "Dt Limite de pagamento:")]
        public DateTime? DataLimitePagamento { get; set; }

        [Required(ErrorMessage = "Informe o Exercício!")]
        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }
    }
}
