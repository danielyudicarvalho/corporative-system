namespace Application.ViewModel.DividaAtiva.Executiva
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class Gerar2ViaBoletoDividaExecutivaViewModel : BaseViewModel
    {
        public int BoletoID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }

        [Display(Name = "Data de Vencimento")]
        [Required(ErrorMessage = "Informe a Data de Vencimento!")]
        public DateTime? DataVencimento { get; set; }
    }
}
