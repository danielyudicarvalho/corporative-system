namespace Application.ViewModel.DividaAtiva.TermoConfissao.Novo
{
    using Base;
    using System.ComponentModel.DataAnnotations;

    public class DividaAtivaTermoConfissaoParcelaNovoViewModel : BaseViewModel
    {
        [Display(Name = "Número:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int NumeroParcela { get; set; }

        [Display(Name = "Nosso Número:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NossoNumeroParcela { get; set; }

        [Display(Name = "Valor:")]
        public string ValorParcela { get; set; }

        [Display(Name = "Data de Vencimento:")]
        public string DataVencimentoParcela { get; set; }

        [Display(Name = "Data de Pagamento:")]
        public string DataPagamento { get; set; }

        [Display(Name = "Valor Pago:")]
        public string ValorPago { get; set; }
    }
}