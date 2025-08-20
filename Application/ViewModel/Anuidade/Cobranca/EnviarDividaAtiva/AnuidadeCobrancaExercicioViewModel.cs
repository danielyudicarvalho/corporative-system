namespace Application.ViewModel.Anuidade.Cobranca.EnviarDividaAtiva
{
    using System;
    using static System.DateTime;

    public class AnuidadeCobrancaExercicioViewModel
    {
        public int Exercicio { get; set; }
        public decimal ValorAnuidade { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal ValorPago { get; set; }
        public decimal ValorCorrigido { get; set; }
        public int TotalParcelasPagas { get; set; }
        public int TotalParcelasEmAberto { get; set; }
        public DateTime DataPrescricao { get; set; }
        public DateTime DataRecebimento { get; set; } = Today;
    }
}