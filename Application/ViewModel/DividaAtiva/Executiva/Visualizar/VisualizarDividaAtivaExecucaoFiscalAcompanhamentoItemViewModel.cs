namespace Application.ViewModel.DividaAtiva.Executiva.Visualizar
{
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarDividaAtivaExecucaoFiscalAcompanhamentoItemViewModel
    {
        public int DividaAtivaExecucaoFiscalAcompanhamentoItemID { get; set; }
        public int DividaAtivaExecucaoFiscalAcompanhamentoID { get; set; }
        public int ExecucaoFiscalAcompanhamentoTipoID { get; set; }
        public ETipoMetadado TipoMetadadoValorID { get; set; }
        public string Texto { get; set; }
        public DateTime? Data { get; set; }
        public decimal? Decimal { get; set; }
        public ESituacaoExecucaoFiscalAcompanhamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public string OterValorLabel()
        {
            switch (TipoMetadadoValorID)
            {
                case ETipoMetadado.Texto:
                    return "Descrição:";
                case ETipoMetadado.Data:
                    return "Data:";
                case ETipoMetadado.Decimal:
                    return "Valor:";
                default:
                    return null;
            }
        }

        public string OterValor()
        {
            switch (TipoMetadadoValorID)
            {
                case ETipoMetadado.Texto:
                    return Texto;
                case ETipoMetadado.Data:
                    return Data.Value.ToShortDateString();
                case ETipoMetadado.Decimal:
                    return Decimal.Value.ToString("C");
                default:
                    return null;
            }
        }

    }
}
