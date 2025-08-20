namespace Application.ViewModel.DividaAtiva.Administrativa.RecuperacaoCredito
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class GearProcessoDividaAtivaRCViewModel : BaseViewModel
    {
        public int RecuperacaoCreditoID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Número do Termo:")]
        public string NumeroTermo { get; set; }

        [Display(Name = "Valor Devido:")]
        public decimal ValorDevido { get; set; }

        public IList<ParcelaEmAbertoRCViewModel> ParcelasEmAberto { get; set; } = new List<ParcelaEmAbertoRCViewModel>();

    }
}
