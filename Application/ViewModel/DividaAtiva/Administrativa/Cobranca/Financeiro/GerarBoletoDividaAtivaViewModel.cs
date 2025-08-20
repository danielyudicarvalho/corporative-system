namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca.Financeiro
{
    using Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class GerarBoletoDividaAtivaViewModel : BaseViewModel
    {
        public int BoletoID { get; set; }
        public int DividaAtivaID { get; set; }

        [Display(Name = "Data de Vencimento")]
        [Required(ErrorMessage = "Informe a Data de Vencimento!")]
        public DateTime? DataVencimento { get; set; }

        [Display(Name = "Data de Vencimento")]
        [Required(ErrorMessage = "Informe a Data de Vencimento!")]
        public DateTime? DataVencimentoBoleto { get; set; }

    }
}
