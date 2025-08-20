namespace Application.ViewModel.Cadastro.Estrutura
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class IntegranteEstruturaBasicaViewModel : BaseViewModel
    {
        public int EstruturaBasicaID { get; set; }

        [Display(Name = "Pessoa:")]
        [Required(ErrorMessage = "Informe a Pessoa Física!")]
        public int? PessoaID { get; set; }

        [Display(Name = "Cargo:")]
        [Required(ErrorMessage = "Informe o Cargo!")]
        public int? CargoID { get; set; }

        [Display(Name = "Número Decisão:")]
        [Required(ErrorMessage = "Informe o Número da Decisão!")]
        [StringLength(20, ErrorMessage = "{0} deve conter no máximo de {1} caracteres!")]
        public string  NumeroDecisao { get; set; }

        public int EstruturaBasicaPessoaEfetivaID { get; set; }
    }
}
