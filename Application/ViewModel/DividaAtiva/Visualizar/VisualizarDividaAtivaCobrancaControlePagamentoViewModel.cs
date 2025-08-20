namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;

    public class VisualizarDividaAtivaCobrancaControlePagamentoViewModel
    {
        public int DividaAtivaCobrancaControlePagamentoID { get; set; }
        public int DividaAtivaCobrancaID { get; set; }
        public int DividaAtivaMemoriaCalculoID { get; set; }
        public int DividaAtivaCobrancaPagamentoID { get; set; }
        public ESituacaoDividaAtivaCobrancaControlePagamento SituacaoValorID { get; set; }
        public ETipoCobrancaDividaAtiva TipoCobrancaValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NomeUsuarioAtualizacao { get; set; }

        public DividaAtivaMemoriaCalculoViewModel MemoriaCalculo { get; set; }
        public VisualizarDividaAtivaCobrancaPagamentoViewModel Pagamento { get; set; }

        public string ObterTipoCobrancaPagamento()
        {
            return $"{TipoCobrancaValorID.Descricao()} <b>({(Pagamento.DividaAtivaTermoConfissao != null ? "Por Termo de confissão" : "À Vista")})</b>";
        }
    }
}