namespace Application.ViewModel.RecuperacaoCredito.Visualizar
{
    using System;

    public class VisualizarRecuperacaoCreditoParcelaTermoViewModel
    {
        public int RecuperacaoCreditoParcelaTermoID { get; set; }
        public int Numero { get; set; }
        public DateTime DataVencimento { get; set; }
        public decimal ValorAtualDevido { get; set; }
        public decimal ValorJurosMora { get; set; }
        public decimal ValorINPC { get; set; }
    }
}