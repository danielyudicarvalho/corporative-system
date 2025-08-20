namespace Application.ViewModel.RecuperacaoCredito.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaRecuperacaoCreditoViewModel : BaseViewModel
    {
        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoRecuperacaoCredito? SituacaoValorID { get; set; }

        [Display(Name = "Situação do Pagamento:")]
        public ESituacaoPagamentoRecuperacaoCredito? SituacaoPagamentoValorID { get; set; }

        [Display(Name = "Tipo da Dívida:")]
        public ETipoDividaRecuperacaoCredito? TipoDividaRecuperacaoCreditoValorID { get; set; }

        public List<ResultadoConsultaRecuperacaoCreditoViewModel> RecuperacoesCreditos { get; set; } = new List<ResultadoConsultaRecuperacaoCreditoViewModel>();
    }
}