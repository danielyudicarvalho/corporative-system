namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using System;

    public class VisualizarDividaAtivaPagamentoMemoriaCalculoViewModel
    {
        public int DividaAtivaPagamentoMemoriaCalculoID { get; set; }
        public int DividaAtivaCobrancaPagamentoID { get; set; }
        public int? BoletoID { get; set; }
        public int DividaAtivaMemoriaCalculoID { get; set; }
        public DateTime DataCadastro { get; set; }

        public DividaAtivaMemoriaCalculoViewModel MemoriaCalculo { get; set; }
    }
}