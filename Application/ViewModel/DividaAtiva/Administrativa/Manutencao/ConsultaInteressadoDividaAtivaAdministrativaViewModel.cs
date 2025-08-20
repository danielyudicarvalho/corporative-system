namespace Application.ViewModel.DividaAtiva.Administrativa.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaInteressadoDividaAtivaAdministrativaViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtiva? SituacaoValorID { get; set; }

        [Display(Name = "Situação do pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public IEnumerable<ResultadoConsultaDividaAtivaAdministrativaViewModel> Dividas { get; set; }
    }
}
