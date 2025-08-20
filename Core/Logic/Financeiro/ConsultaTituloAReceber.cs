namespace Core.Logic.Financeiro
{
    using ConstantTypes;
    using ConstantTypes.Financeiro;

    public class ConsultaTituloAReceber
    {
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string NumeroRegistroVisto { get; set; }
        public ESituacaoTitulo? SituacaoValorID { get; set; }
        public ESituacaoBoleto? SituacaoPagamentoValorID { get; set; }
        public ETipoCriterioCobranca? TipoCriterioCobrancaID { get; set; }
        public ETipoBaixaTitulo? TipoBaixaValorID { get; set; }
        public decimal? ComSaldoAte { get; set; }
        public int? TaxaID { get; set; }
    }
}
