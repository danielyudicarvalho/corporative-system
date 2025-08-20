namespace Application.ViewModel.RecuperacaoCredito
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;

    public class RecuperacaoCreditoMenuViewModel : BaseViewModel
    {
        public int RecuperacaoCreditoID { get; set; }
        public EPassoRecuperacaoCredito PassoValorID { get; set; }
        public ETipoDividaRecuperacaoCredito TipoDividaRecuperacaoCreditoValorID { get; set; }
        public string RazaoSocial { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }
    }
}