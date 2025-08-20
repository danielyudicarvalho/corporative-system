namespace Application.ViewModel.DividaAtiva.Executiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;

    public class VisualizarDividaAtivaExecucaoFiscalAcompanhamentoViewModel
    {
        public int DividaAtivaExecucaoFiscalAcompanhamentoID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public ETipoAcompanhamentoAcaoExecucaoFiscal TipoAcompanhamentoValorID { get; set; }
        public ESituacaoExecucaoFiscalAcompanhamento SituacaoValorID { get; set; }
        public string Justificativa { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public List<VisualizarDividaAtivaExecucaoFiscalAcompanhamentoItemViewModel> Itens { get; set; } = new List<VisualizarDividaAtivaExecucaoFiscalAcompanhamentoItemViewModel>();
    }
}