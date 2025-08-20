namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarDividaAtivaAnuidadeViewModel
    {
        public int DividaAtivaAnuidadeID { get; set; }
        public int DividaAtivaID { get; set; }
        public int Exercicio { get; set; }
        public DateTime DataPrescricao { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorPago { get; set; }
        public decimal ValorDevido { get; set; }
        public int TotalParcelasPagas { get; set; }
        public int TotalParcelasEmAberto { get; set; }
        public int? AnuidadeProfissionalID { get; set; }
        public int? AnuidadeEmpresaID { get; set; }
        public ESituacaoDividaAtivaAnuidade SituacaoValorID { get; set; }
    }
}