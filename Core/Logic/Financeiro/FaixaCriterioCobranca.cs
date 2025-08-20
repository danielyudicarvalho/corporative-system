namespace Core.Logic.Financeiro
{
    public class FaixaCriterioCobranca
    {
        public int FaixaCriterioCobrancaID { get; set; }

        public int CriterioCobrancaID { get; set; }
        public virtual CriterioCobranca CriterioCobranca { get; set; }
                
        public int? NaturezaFinanceiraID { get; set; }
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }

        public decimal Inicio { get; set; }
        public decimal? Fim { get; set; }
        public decimal Valor { get; set; }
    }
}