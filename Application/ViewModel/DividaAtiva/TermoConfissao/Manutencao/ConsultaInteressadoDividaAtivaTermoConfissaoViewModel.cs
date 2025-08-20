namespace Application.ViewModel.DividaAtiva.TermoConfissao.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaInteressadoDividaAtivaTermoConfissaoViewModel : BaseViewModel
    {
        [Display(Name = "Número do Processo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaCobrancaPagamento? SituacaoValorID { get; set; }

        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoDividaAtivaCobrancaTermoConfissao? SituacaoPagamentoValorID { get; set; }

        public List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel> Termos { get; set; } = new List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel>();
    }
}