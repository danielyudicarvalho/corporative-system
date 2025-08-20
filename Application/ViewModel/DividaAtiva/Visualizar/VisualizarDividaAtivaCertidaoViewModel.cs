namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarDividaAtivaCertidaoViewModel
    {
        public int DividaAtivaCertidaoID { get; set; }
        public int? DividaAtivaCertidaoAnteriorID { get; set; }
        public string Numero { get; set; }
        public string NumeroFormatado { get; set; }
        public DateTime DataEmissao { get; set; }
        public decimal Valor { get; set; }
        public int? DividaAtivaMemoriaCalculoID { get; set; }
        public DateTime? DataEnvioProtesto { get; set; }
        public DateTime? DataProtesto { get; set; }
        public DateTime? DataPagamentoCartorio { get; set; }
        public string Cartorio { get; set; }
        public int? DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public DateTime? DataAssinatura { get; set; }
        public ESituacaoCertidaoDividaAtiva SituacaoValorID { get; set; }

        public VisualizarDividaAtivaCertidaoViewModel CertidaoDividaAtivaAnterior { get; set; }
        public VisualizarDividaAtivaMemoriaCalculoViewModel MemoriaCalculo { get; set; }
        public VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel ExecucaoFiscal { get; set; }
        public VisualizarDividaAtivaCobrancaViewModel Cobranca { get; set; }
    }
}