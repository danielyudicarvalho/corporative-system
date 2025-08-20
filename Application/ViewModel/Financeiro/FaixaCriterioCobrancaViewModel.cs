namespace Application.ViewModel.Financeiro
{
    using Base;

    public class FaixaCriterioCobrancaViewModel : BaseViewModel
    {
        public int FaixaCriterioCobrancaID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public int? NaturezaFinanceiraID { get; set; }
        public decimal Inicio { get; set; }
        public decimal? Fim { get; set; }
        public decimal Valor { get; set; }

        public string IntervaloFaixaStr()
        {
            return $"{Inicio:G} até {(Fim.HasValue ? $"{Fim:G}" : "∞")} - {Valor:C}";
        }
    }
}