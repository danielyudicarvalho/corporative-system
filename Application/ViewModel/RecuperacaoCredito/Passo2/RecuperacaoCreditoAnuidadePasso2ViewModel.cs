namespace Application.ViewModel.RecuperacaoCredito.Passo2
{
    public class RecuperacaoCreditoAnuidadePasso2ViewModel
    {
        public int? AnuidadeProfissionalID { get; set; }
        public int? AnuidadeEmpresaID { get; set; }
        public int Ano { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal ValorMulta { get; set; }
        public decimal ValorPago { get; set; }
        public decimal ValorTotalDevido { get; set; }
    }
}