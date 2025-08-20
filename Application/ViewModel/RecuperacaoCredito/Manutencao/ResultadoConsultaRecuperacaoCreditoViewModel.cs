namespace Application.ViewModel.RecuperacaoCredito.Manutencao
{
    using Domain.Logic.ConstantTypes;

    public class ResultadoConsultaRecuperacaoCreditoViewModel
    {
        public int RecuperacaoCreditoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public ESituacaoRecuperacaoCredito SituacaoValorID { get; set; }
        public ESituacaoPagamentoRecuperacaoCredito? SituacaoPagamentoValorID { get; set; }
        public ETipoDividaRecuperacaoCredito TipoDividaRecuperacaoCreditoValorID { get; set; }
        public EPassoRecuperacaoCredito PassoValorID { get; set; }
    }
}