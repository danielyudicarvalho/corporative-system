namespace Application.ViewModel.Financeiro.ContaBancaria
{
    using Base;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System.ComponentModel.DataAnnotations;

    public class NovaContaBancariaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Banco:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? BancoID { get; set; }

        [Display(Name = "Tipo da Conta:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EContaBancaria? ContaBancariaValorID { get; set; }

        [Display(Name = "Agência:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(10, ErrorMessage = "O Número deve ter no máximo 10 caracteres.")]
        public string AgenciaNumero { get; set; }

        [Display(Name = "Agência Dv.:"), StringLength(1, ErrorMessage = "O Dígito deve ter 1 caractere.")]
        public string AgenciaDigito { get; set; }

        [Display(Name = "Conta:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(30, ErrorMessage = "O Número deve ter no máximo 30 caracteres.")]
        public string ContaNumero { get; set; }

        [Display(Name = "Conta Dv.:"), StringLength(1, ErrorMessage = "O Dígito deve ter 1 caractere.")]
        public string ContaDigito { get; set; }

        [Display(Name = "Código Operação:")]
        public int? CodigoOperacao { get; set; }
    }
}