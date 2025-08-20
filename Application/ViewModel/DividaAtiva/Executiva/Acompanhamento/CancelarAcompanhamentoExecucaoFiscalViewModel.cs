namespace Application.ViewModel.DividaAtiva.Executiva.Acompanhamento
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    public class CancelarAcompanhamentoExecucaoFiscalViewModel : BaseViewModel
    {
        public int DividaAtivaExecucaoFiscalAcompanhamentoID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }

        [Display(Name = "Justificativa:")]
        [Required(ErrorMessage = "Informe a justificativa!")]
        public string Justificativa { get; set; }
    }
}
