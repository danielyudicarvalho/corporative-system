namespace Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao
{
    public class ResumoValorRecuperacaoCreidito
    {
        public decimal Valor { get; set; }
        public decimal ValorJuros { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal ValorDevido { get; set; }
        public string FormaPagamento { get; set; }
        public decimal PorcentagemDesconto { get; set; }
    }
}
