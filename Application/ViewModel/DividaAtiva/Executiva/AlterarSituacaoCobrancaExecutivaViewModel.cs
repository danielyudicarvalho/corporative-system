namespace Application.ViewModel.DividaAtiva.Executiva
{
    using System.Web.Mvc;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class AlterarSituacaoCobrancaExecutivaViewModel : BaseViewModel
    {
        public AlterarSituacaoCobrancaExecutivaViewModel() { }

        public AlterarSituacaoCobrancaExecutivaViewModel(int id)
        {
            DividaAtivaCobrancaExecucaoFiscalID = id;
        }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }

        [Display(Name = "Justificativa:"),AllowHtml]
        [Required(ErrorMessage = "Informe a justificativa!")]
        public string Justificativa { get; set; }
    }
}
