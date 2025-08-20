namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using System;

    public class VisualizarDividaAtivaCobrancaMemoriaCalculoViewModel
    {
        public int DividaAtivaCobrancaMemoriaCalculoID { get; set; }
        public int DividaAtivaCobrancaID { get; set; }
        public int DividaAtivaMemoriaCalculoID { get; set; }
        public int? DividaAtivaAnuidadeID { get; set; }
        public int? DividaAtivaAIID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public decimal? ValorOriginalMemoriaCalculo { get; set; }
        public decimal? ValorAtualizadoMemoriaCalculo { get; set; }
        public string CalculoMemoriaCalculo { get; set; }
        public DateTime? DataTermoInicial { get; set; }
        public DateTime? DataPrescricao { get; set; }

        public int? ExercicioDividaAtivaAnuidade { get; set; }
        public DateTime? DataPrescricaoDividaAtivaAnuidade { get; set; }
        public DateTime? DataTermoInicialDividaAtivaAnuidade { get; set; }
        public DateTime? DataTermoInicialDividaAtivaAutoInfracao { get; set; }
        
    }
}