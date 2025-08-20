namespace Application.ViewModel.DividaAtiva.Executiva
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class InformarQuitacaoExecucaoFiscalViewModel : BaseViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }

        [Display(Name = "Valor pago:")]
        [Required(ErrorMessage = "Informe o Valor pago!")]
        public decimal? ValorPago { get; set; }

        [Display(Name = "Data do Pagamento:")]
        [Required(ErrorMessage = "Informe a Data do Pagamento!")]
        public DateTime? DataPagamento { get; set; }
    }
}
