namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using Domain.Logic.ConstantTypes;

    public class VisualizarRecuperacaoCreditoAnuidadeViewModel
    {
        public int RecuperacaoCreditoAnuidadeID { get; set; }
        public int Ano { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal ValorMulta { get; set; }
        public decimal ValorPago { get; set; }
        public decimal ValorTotalDevido { get; set; }
        public ESituacaoRecuperacaoCreditoAnuidade SituacaoValorID { get; set; }
    }
}