namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarDividaAtivaParcelaRescindidaViewModel
    {
        public int DividaAtivaParcelaRescindidaID { get; set; }
        public int? RecuperacaoCreditoParcelaID { get; set; }
        public int? AnuidadeProfissionalParcelaID { get; set; }
        public int? AnuidadeEmpresaParcelaID { get; set; }
        public decimal Valor { get; set; }
        public int NumeroParcela { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoDividaAtivaParcelaRescindida SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
