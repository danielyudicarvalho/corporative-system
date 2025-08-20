namespace Application.ViewModel.DividaAtiva.TermoConfissao
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Base;
    public class GerarBoletoUnificadoTermoConfissaoViewModel : BaseViewModel
    {
        public int DividaAtivaTermoConfissaoID { get; set; }

        [Display(Name = "Número do Termo:")]
        public string NumeroTermo { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Quantidade de Parcelas:")]
        public int QuantidadeParcela { get; set; }

        [Display(Name = "Total de Parcelas Pagas:")]
        public int TotalParcelasPagas { get; set; }

        [Display(Name = "Data de Vencimento")]
        [Required(ErrorMessage = "Informe a Data de Vencimento!")]
        public DateTime? DataVencimento { get; set; }

        [Display(Name = "Parcela:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int Parcela { get; set; }

        public IList<VisualizarDividaAtivaTermoConfissaoParcelaViewModel> ParcelasEmAberto { get; set; } = new List<VisualizarDividaAtivaTermoConfissaoParcelaViewModel>();
    }
}
