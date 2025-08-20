namespace Application.ViewModel.DividaAtiva.Administrativa.TermoConfissao
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class GerarProcessoDividaAtivaTermoConfissaoViewModel : BaseViewModel
    {
        public int DividaID { get; set; }
        public int DividaAtivaTermoConfissaoID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Número do Termo:")]
        public string NumeroTermo { get; set; }

        [Display(Name = "Valor Devido:")]
        public decimal ValorDevido { get; set; }
        public IList<ParcelaEmAbertoTermoConfissaoViewModel> ParcelasEmAberto { get; set; } = new List<ParcelaEmAbertoTermoConfissaoViewModel>();
    }
}
