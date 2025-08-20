namespace Application.ViewModel.DividaAtiva.Executiva.Visualizar
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel
    {
        public ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID { get; set; }
        public decimal ValorAcompanhamento { get; set; }
        public ETipoAcompanhamentoAcaoExecucaoFiscal TipoAcompanhamento { get; set; }
        public int? DividaAtivaExecucaoFiscalAcompanhamentoItemID { get; set; }
        public int? MemoriaCalculoAcompanhamentoID { get; set; }
        public decimal MemoriaCalculoValorOriginal { get; set; }
        public decimal MemoriaCalculoValorAtualizado { get; set; }
        public string MemoriaCalculoCalculo { get; set; }
        public DateTime MemoriaCalculoData { get; set; }
        public decimal? ValorDesconto { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public string DescricaoMotivo { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
    }
}