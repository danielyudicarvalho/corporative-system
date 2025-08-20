namespace Application.ViewModel.DividaAtiva.Executiva.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaInteressadoDividaAtivaExecutivaViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaExecutiva? SituacaoValorID { get; set; }

        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }

        public IEnumerable<ResultadoConsultaCobrancaDividaAtivaExecutivaViewModel> Dividas { get; set; }
    }
}