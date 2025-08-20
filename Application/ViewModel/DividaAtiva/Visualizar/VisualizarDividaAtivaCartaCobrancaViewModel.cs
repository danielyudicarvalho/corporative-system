namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using System;

    public class VisualizarDividaAtivaCartaCobrancaViewModel
    {
        public int DividaAtivaCartaCobrancaID { get; set; }
        public int? DividaAtivaMemoriaCalculoID { get; set; }
        public string NumeroAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public DateTime? DataPostagemAR { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime? DataVencimento { get; set; }
        public DateTime? DataConsultaExterna { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public VisualizarDividaAtivaMemoriaCalculoViewModel DividaAtivaMemoriaCalculo { get; set; }
    }
}