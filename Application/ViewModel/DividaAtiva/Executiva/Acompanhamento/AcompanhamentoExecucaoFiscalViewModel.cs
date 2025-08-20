namespace Application.ViewModel.DividaAtiva.Executiva.Acompanhamento
{
    using System.Collections.Generic;
    using Base;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.ComponentModel.DataAnnotations;
    public class AcompanhamentoExecucaoFiscalViewModel : BaseViewModel
    {
        public AcompanhamentoExecucaoFiscalViewModel() { }

        public AcompanhamentoExecucaoFiscalViewModel(IList<ExecucaoFiscalAcompanhamentoTipoViewModel> tipos)
        {
            foreach (var tipo in tipos)
                Itens.Add(new AcompanhamentoItemExecucaoFiscalViewModel(tipo));
        }

        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        [Display(Name = "Tipo Acompanhamento:")]
        [Required(ErrorMessage = "Informe o Tipo do Acompanhamento!")]
        public ETipoAcompanhamentoAcaoExecucaoFiscal? TipoAcompanhamentoValorID { get; set; }

        public List<AcompanhamentoItemExecucaoFiscalViewModel> Itens { get; set; } = new List<AcompanhamentoItemExecucaoFiscalViewModel>();
    }
}
